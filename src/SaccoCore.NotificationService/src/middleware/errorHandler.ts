import { NextFunction, Request, Response } from 'express';
import { ZodError } from 'zod';
import { logger } from '../config/logger';
import { isAppError } from '../errors/AppError';

// Express only recognizes an error-handling middleware if it has exactly 4 parameters,
// so _next must stay even though it's unused.
export function errorHandler(err: unknown, req: Request, res: Response, _next: NextFunction) {
  if (isAppError(err)) {
    if (err.statusCode >= 500) {
      logger.error({ err, path: req.path }, err.message);
    } else {
      logger.warn({ errorCode: err.errorCode, path: req.path }, err.message);
    }

    res.status(err.statusCode).json({
      error: err.errorCode,
      message: err.message,
      details: err.details,
    });
    return;
  }

  // Defensive: schemas are parsed inside controllers, but guard here in case one slips through.
  if (err instanceof ZodError) {
    logger.warn({ issues: err.issues, path: req.path }, 'Unhandled validation error');
    res.status(400).json({ error: 'VALIDATION_ERROR', message: 'Invalid request', details: err.issues });
    return;
  }

  logger.error({ err, path: req.path }, 'Unhandled error');
  res.status(500).json({ error: 'INTERNAL_ERROR', message: 'An unexpected error occurred' });
}
