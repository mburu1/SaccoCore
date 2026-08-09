import { NextFunction, Request, Response } from 'express';
import { ValidationError } from '../errors/AppError';
import {
  createNotification,
  dispatchNotification,
  getNotification,
  listNotifications,
} from '../services/notification.service';
import {
  createNotificationSchema,
  listNotificationsQuerySchema,
  notificationIdParamsSchema,
} from '../validation/notification.schema';

export async function createNotificationHandler(req: Request, res: Response, next: NextFunction) {
  try {
    const parsed = createNotificationSchema.safeParse(req.body);

    if (!parsed.success) {
      throw new ValidationError('Invalid notification payload', parsed.error.issues);
    }

    const notification = await createNotification(parsed.data);
    res.status(201).json(notification);
  } catch (error) {
    next(error);
  }
}

export async function listNotificationsHandler(req: Request, res: Response, next: NextFunction) {
  try {
    const parsed = listNotificationsQuerySchema.safeParse(req.query);

    if (!parsed.success) {
      throw new ValidationError('Invalid query parameters', parsed.error.issues);
    }

    const notifications = await listNotifications(parsed.data);
    res.status(200).json(notifications);
  } catch (error) {
    next(error);
  }
}

export async function getNotificationHandler(req: Request<{ id: string }>, res: Response, next: NextFunction) {
  try {
    const parsedParams = notificationIdParamsSchema.safeParse(req.params);

    if (!parsedParams.success) {
      throw new ValidationError('Invalid notification id', parsedParams.error.issues);
    }

    const notification = await getNotification(parsedParams.data.id);
    res.status(200).json(notification);
  } catch (error) {
    next(error);
  }
}

export async function dispatchNotificationHandler(req: Request<{ id: string }>, res: Response, next: NextFunction) {
  try {
    const parsedParams = notificationIdParamsSchema.safeParse(req.params);

    if (!parsedParams.success) {
      throw new ValidationError('Invalid notification id', parsedParams.error.issues);
    }

    await dispatchNotification(parsedParams.data.id);
    res.status(204).send();
  } catch (error) {
    next(error);
  }
}
