import { pool } from '../config/database';
import { CreateNotificationInput, Notification, NotificationStatus } from '../models/notification.model';

interface NotificationRow {
  id: string;
  member_id: string;
  channel: 'email' | 'sms';
  recipient: string;
  subject: string | null;
  message: string;
  status: NotificationStatus;
  failure_reason: string | null;
  created_at: Date;
  sent_at: Date | null;
}

function toNotification(row: NotificationRow): Notification {
  return {
    id: row.id,
    memberId: row.member_id,
    channel: row.channel,
    recipient: row.recipient,
    subject: row.subject,
    message: row.message,
    status: row.status,
    failureReason: row.failure_reason,
    createdAt: row.created_at,
    sentAt: row.sent_at,
  };
}

export interface ListNotificationsFilter {
  memberId?: string;
  status?: NotificationStatus;
  limit: number;
  offset: number;
}

export const notificationRepository = {
  async insert(input: CreateNotificationInput): Promise<Notification> {
    const result = await pool.query<NotificationRow>(
      `INSERT INTO notifications (member_id, channel, recipient, subject, message, status)
       VALUES ($1, $2, $3, $4, $5, 'pending')
       RETURNING *`,
      [input.memberId, input.channel, input.recipient, input.subject ?? null, input.message],
    );

    return toNotification(result.rows[0]);
  },

  async findById(id: string): Promise<Notification | null> {
    const result = await pool.query<NotificationRow>('SELECT * FROM notifications WHERE id = $1', [id]);
    return result.rows[0] ? toNotification(result.rows[0]) : null;
  },

  async list(filter: ListNotificationsFilter): Promise<Notification[]> {
    const conditions: string[] = [];
    const values: unknown[] = [];

    if (filter.memberId) {
      values.push(filter.memberId);
      conditions.push(`member_id = $${values.length}`);
    }

    if (filter.status) {
      values.push(filter.status);
      conditions.push(`status = $${values.length}`);
    }

    const whereClause = conditions.length > 0 ? `WHERE ${conditions.join(' AND ')}` : '';

    values.push(filter.limit);
    const limitParam = `$${values.length}`;
    values.push(filter.offset);
    const offsetParam = `$${values.length}`;

    const result = await pool.query<NotificationRow>(
      `SELECT * FROM notifications ${whereClause} ORDER BY created_at DESC LIMIT ${limitParam} OFFSET ${offsetParam}`,
      values,
    );

    return result.rows.map(toNotification);
  },

  async markSent(id: string): Promise<Notification> {
    const result = await pool.query<NotificationRow>(
      `UPDATE notifications SET status = 'sent', sent_at = now(), failure_reason = NULL WHERE id = $1 RETURNING *`,
      [id],
    );

    return toNotification(result.rows[0]);
  },

  async markFailed(id: string, reason: string): Promise<Notification> {
    const result = await pool.query<NotificationRow>(
      `UPDATE notifications SET status = 'failed', failure_reason = $2 WHERE id = $1 RETURNING *`,
      [id, reason],
    );

    return toNotification(result.rows[0]);
  },
};
