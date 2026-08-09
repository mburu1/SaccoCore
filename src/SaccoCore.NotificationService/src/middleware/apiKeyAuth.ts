import { timingSafeEqual } from 'crypto';
import { NextFunction, Request, Response } from 'express';
import { env } from '../config/env';

function safeCompare(a: string, b: string): boolean {
  const bufferA = Buffer.from(a);
  const bufferB = Buffer.from(b);

  // timingSafeEqual throws on mismatched lengths rather than returning false.
  if (bufferA.length !== bufferB.length) {
    return false;
  }

  return timingSafeEqual(bufferA, bufferB);
}

export function apiKeyAuth(req: Request, res: Response, next: NextFunction) {
  const providedKey = req.header('X-Internal-Api-Key');

  if (!env.internalApiKey || !providedKey || !safeCompare(providedKey, env.internalApiKey)) {
    res.status(401).json({ error: 'Unauthorized' });
    return;
  }

  next();
}
