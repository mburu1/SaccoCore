import { env } from '../config/env';
import { logger } from '../config/logger';
import { ExternalServiceError } from '../errors/AppError';

interface AfricasTalkingRecipient {
  number: string;
  status: string;
  statusCode: number;
  cost: string;
  messageId: string;
}

interface AfricasTalkingResponse {
  SMSMessageData: {
    Message: string;
    Recipients: AfricasTalkingRecipient[];
  };
}

// https://developers.africastalking.com/docs/sms/sending/bulk - these codes all mean the
// gateway accepted the message for delivery; anything else is a rejection worth surfacing.
const ACCEPTED_STATUS_CODES = new Set([100, 101, 102]);

export async function sendSms(to: string, message: string): Promise<void> {
  if (!env.sms.apiKey || !env.sms.username) {
    throw new ExternalServiceError('SMS provider is not configured');
  }

  const body = new URLSearchParams({
    username: env.sms.username,
    to,
    message,
  });

  if (env.sms.senderId) {
    body.set('from', env.sms.senderId);
  }

  let response: Response;
  try {
    response = await fetch(`${env.sms.baseUrl}/version1/messaging`, {
      method: 'POST',
      headers: {
        apiKey: env.sms.apiKey,
        'Content-Type': 'application/x-www-form-urlencoded',
        Accept: 'application/json',
      },
      body,
    });
  } catch (error) {
    logger.error({ error, to }, 'SMS gateway request failed');
    throw new ExternalServiceError('Failed to reach SMS gateway', error);
  }

  if (!response.ok) {
    const responseBody = await response.text();
    logger.error({ status: response.status, responseBody, to }, 'SMS gateway rejected the request');
    throw new ExternalServiceError(`SMS gateway responded with status ${response.status}`, responseBody);
  }

  const payload = (await response.json()) as AfricasTalkingResponse;
  const recipient = payload.SMSMessageData?.Recipients?.[0];

  if (!recipient || !ACCEPTED_STATUS_CODES.has(recipient.statusCode)) {
    logger.error({ payload, to }, 'SMS gateway did not accept the message for delivery');
    throw new ExternalServiceError(recipient?.status ?? 'SMS gateway rejected the message', payload);
  }
}
