import dotenv from 'dotenv';

dotenv.config();

export const env = {
  nodeEnv: process.env.NODE_ENV ?? 'development',
  port: Number(process.env.PORT ?? 4000),
  logLevel: process.env.LOG_LEVEL ?? 'info',
  databaseUrl: process.env.DATABASE_URL ?? '',
  smtp: {
    host: process.env.SMTP_HOST ?? '',
    port: Number(process.env.SMTP_PORT ?? 587),
    user: process.env.SMTP_USER ?? '',
    password: process.env.SMTP_PASSWORD ?? '',
    from: process.env.SMTP_FROM ?? 'notifications@saccocore.local',
  },
  sms: {
    // Africa's Talking (the standard SMS gateway for Kenya-based Sacco/M-Pesa systems):
    // username is "sandbox" in the AT sandbox environment, a real app username in production.
    username: process.env.SMS_PROVIDER_USERNAME ?? '',
    apiKey: process.env.SMS_PROVIDER_API_KEY ?? '',
    senderId: process.env.SMS_PROVIDER_SENDER_ID ?? '',
    baseUrl: process.env.SMS_PROVIDER_BASE_URL ?? 'https://api.sandbox.africastalking.com',
  },
  internalApiKey: process.env.INTERNAL_API_KEY ?? '',
} as const;
