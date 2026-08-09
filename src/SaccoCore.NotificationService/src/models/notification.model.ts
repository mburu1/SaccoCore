export type NotificationChannel = 'email' | 'sms';

export type NotificationStatus = 'pending' | 'sent' | 'failed';

export interface Notification {
  id: string;
  memberId: string;
  channel: NotificationChannel;
  recipient: string;
  subject: string | null;
  message: string;
  status: NotificationStatus;
  failureReason: string | null;
  createdAt: Date;
  sentAt: Date | null;
}

export interface CreateNotificationInput {
  memberId: string;
  channel: NotificationChannel;
  recipient: string;
  subject?: string;
  message: string;
}
