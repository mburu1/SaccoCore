import { Pool } from 'pg';
import { env } from './env';
import { logger } from './logger';

export const pool = new Pool({
  connectionString: env.databaseUrl,
});

// Idle client errors (e.g. a connection dropped by the server) surface here rather than as
// unhandled rejections - without this listener, Node would crash the process on such errors.
pool.on('error', (error) => {
  logger.error({ error }, 'Unexpected error on idle Postgres client');
});

export async function checkDatabaseConnection(): Promise<boolean> {
  try {
    await pool.query('SELECT 1');
    return true;
  } catch (error) {
    logger.error({ error }, 'Database connectivity check failed');
    return false;
  }
}
