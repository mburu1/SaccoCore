import { z } from 'zod';

// E.164: leading '+', then 7-15 digits with no leading zero.
const E164_REGEX = /^\+[1-9]\d{6,14}$/;

const emailNotificationSchema = z.object({
  channel: z.literal('email'),
  memberId: z.uuid(),
  recipient: z.email(),
  subject: z.string().trim().min(1).max(200),
  message: z.string().trim().min(1).max(10_000),
});

const smsNotificationSchema = z.object({
  channel: z.literal('sms'),
  memberId: z.uuid(),
  recipient: z.string().regex(E164_REGEX, 'recipient must be an E.164 phone number, e.g. +254712345678'),
  subject: z.string().trim().max(200).optional(),
  // Kept generous for concatenated (multi-part) SMS; the gateway itself enforces per-segment limits.
  message: z.string().trim().min(1).max(918),
});

export const createNotificationSchema = z.discriminatedUnion('channel', [
  emailNotificationSchema,
  smsNotificationSchema,
]);

export type CreateNotificationRequest = z.infer<typeof createNotificationSchema>;

export const notificationIdParamsSchema = z.object({
  id: z.uuid(),
});

export const listNotificationsQuerySchema = z.object({
  memberId: z.uuid().optional(),
  status: z.enum(['pending', 'sent', 'failed']).optional(),
  limit: z.coerce.number().int().min(1).max(100).default(20),
  offset: z.coerce.number().int().min(0).default(0),
});

export type ListNotificationsQuery = z.infer<typeof listNotificationsQuerySchema>;
