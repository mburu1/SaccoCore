import { Router } from 'express';
import {
  createNotificationHandler,
  dispatchNotificationHandler,
  getNotificationHandler,
  listNotificationsHandler,
} from '../controllers/notifications.controller';

export const notificationsRouter = Router();

notificationsRouter.post('/', createNotificationHandler);
notificationsRouter.get('/', listNotificationsHandler);
notificationsRouter.get('/:id', getNotificationHandler);
notificationsRouter.post('/:id/dispatch', dispatchNotificationHandler);
