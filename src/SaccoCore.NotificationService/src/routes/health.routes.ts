import { Router } from 'express';
import { checkDatabaseConnection } from '../config/database';

export const healthRouter = Router();

// Liveness: is the process up? No dependency checks - a flapping DB shouldn't cause the
// orchestrator to kill and restart a perfectly healthy process.
healthRouter.get('/live', (_req, res) => {
  res.json({ status: 'ok' });
});

// Readiness: can this instance actually serve traffic? Used by load balancers/orchestrators
// to decide whether to route requests here.
healthRouter.get('/ready', async (_req, res) => {
  const databaseReachable = await checkDatabaseConnection();

  if (!databaseReachable) {
    res.status(503).json({ status: 'unavailable', database: 'down' });
    return;
  }

  res.json({ status: 'ok', database: 'up' });
});

// Root alias kept for existing infra probes configured against '/health'.
healthRouter.get('/', (_req, res) => {
  res.json({ status: 'ok' });
});
