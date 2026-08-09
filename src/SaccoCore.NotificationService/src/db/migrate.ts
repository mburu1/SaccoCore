import { readFileSync } from 'fs';
import { join } from 'path';
import { pool } from '../config/database';
import { logger } from '../config/logger';

async function migrate(): Promise<void> {
  const schemaPath = join(__dirname, 'schema.sql');
  const schema = readFileSync(schemaPath, 'utf-8');

  logger.info({ schemaPath }, 'Applying database schema');
  await pool.query(schema);
  logger.info('Schema applied successfully');
}

migrate()
  .catch((error: unknown) => {
    logger.error({ error }, 'Migration failed');
    process.exitCode = 1;
  })
  .finally(() => {
    void pool.end();
  });
