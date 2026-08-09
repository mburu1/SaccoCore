import nodemailer from 'nodemailer';
import { env } from '../config/env';
import { logger } from '../config/logger';
import { ExternalServiceError } from '../errors/AppError';

const transporter = nodemailer.createTransport({
  host: env.smtp.host,
  port: env.smtp.port,
  // Port 465 is implicit TLS; 587/25 negotiate TLS via STARTTLS after connecting in plaintext.
  secure: env.smtp.port === 465,
  auth: {
    user: env.smtp.user,
    pass: env.smtp.password,
  },
});

export async function sendEmail(to: string, subject: string, body: string): Promise<void> {
  if (!env.smtp.host) {
    throw new ExternalServiceError('SMTP is not configured');
  }

  try {
    await transporter.sendMail({
      from: env.smtp.from,
      to,
      subject,
      text: body,
    });
  } catch (error) {
    logger.error({ error, to }, 'SMTP send failed');
    throw new ExternalServiceError('Failed to send email', error);
  }
}
