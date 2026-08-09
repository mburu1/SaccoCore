import express from 'express';
import cors from 'cors';
import pinoHttp from 'pino-http';
import { pool } from './config/database';
import { env } from './config/env';
import { logger } from './config/logger';
import { apiKeyAuth } from './middleware/apiKeyAuth';
import { errorHandler } from './middleware/errorHandler';
import { notFoundHandler } from './middleware/notFoundHandler';
import { healthRouter } from './routes/health.routes';
import { notificationsRouter } from './routes/notifications.routes';

const app = express();

app.disable('x-powered-by');
app.use(cors());
app.use(express.json());
app.use(pinoHttp({ logger }));

app.use('/health', healthRouter);
app.use('/api/notifications', apiKeyAuth, notificationsRouter);

app.use(notFoundHandler);
app.use(errorHandler);

const server = app.listen(env.port, () => {
  logger.info({ port: env.port, nodeEnv: env.nodeEnv }, 'SaccoCore.NotificationService listening');
});

let shuttingDown = false;

function shutdown(signal: string): void {
  if (shuttingDown) {
    return;
  }
  shuttingDown = true;

  logger.info({ signal }, 'Shutting down');

  server.close((closeError) => {
    if (closeError) {
      logger.error({ error: closeError }, 'Error while closing HTTP server');
    }

    pool
      .end()
      .catch((error: unknown) => logger.error({ error }, 'Error while closing database pool'))
      .finally(() => process.exit(closeError ? 1 : 0));
  });

  // Belt-and-braces: force-exit if in-flight requests don't drain within a bounded window.
  setTimeout(() => {
    logger.error('Forced shutdown after timeout');
    process.exit(1);
  }, 10_000).unref();
}

process.on('SIGTERM', () => shutdown('SIGTERM'));
process.on('SIGINT', () => shutdown('SIGINT'));
