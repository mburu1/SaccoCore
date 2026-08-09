import { NotFoundError } from '../errors/AppError';
import { CreateNotificationInput, Notification } from '../models/notification.model';
import { ListNotificationsFilter, notificationRepository } from '../repositories/notification.repository';
import { sendEmail } from './email.service';
import { sendSms } from './sms.service';

export async function createNotification(input: CreateNotificationInput): Promise<Notification> {
  return notificationRepository.insert(input);
}

export async function getNotification(id: string): Promise<Notification> {
  const notification = await notificationRepository.findById(id);

  if (!notification) {
    throw new NotFoundError(`Notification ${id} not found`);
  }

  return notification;
}

export async function listNotifications(filter: ListNotificationsFilter): Promise<Notification[]> {
  return notificationRepository.list(filter);
}

export async function dispatchNotification(notificationId: string): Promise<Notification> {
  const notification = await getNotification(notificationId);

  // Already delivered: treat as a no-op rather than sending a duplicate SMS/email.
  if (notification.status === 'sent') {
    return notification;
  }

  try {
    if (notification.channel === 'email') {
      await sendEmail(notification.recipient, notification.subject ?? '', notification.message);
    } else {
      await sendSms(notification.recipient, notification.message);
    }
  } catch (error) {
    const reason = error instanceof Error ? error.message : 'Unknown dispatch failure';
    await notificationRepository.markFailed(notificationId, reason);
    throw error;
  }

  return notificationRepository.markSent(notificationId);
}
