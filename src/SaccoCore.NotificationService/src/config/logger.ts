import pino from 'pino';
import { env } from './env';

export const logger = pino({
  level: env.logLevel,
  // Pretty-print in dev only; production expects structured JSON on stdout for log aggregation.
  transport:
    env.nodeEnv === 'development'
      ? { target: 'pino-pretty', options: { colorize: true, translateTime: 'HH:MM:ss', ignore: 'pid,hostname' } }
      : undefined,
});
