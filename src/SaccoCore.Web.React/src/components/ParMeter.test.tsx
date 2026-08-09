import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import { ParMeter } from './ParMeter';

describe('ParMeter', () => {
  it('classifies a low ratio as Good', () => {
    render(<ParMeter ratio={0.03} />);

    expect(screen.getByText('Good')).toBeInTheDocument();
    expect(screen.getByText('3.00%')).toBeInTheDocument();
  });

  it('treats the 5% boundary itself as still Good (inclusive threshold)', () => {
    render(<ParMeter ratio={0.05} />);

    expect(screen.getByText('Good')).toBeInTheDocument();
  });

  it('classifies a ratio just above the Good threshold as Watch', () => {
    render(<ParMeter ratio={0.06} />);

    expect(screen.getByText('Watch')).toBeInTheDocument();
  });

  it('classifies a ratio just above the Watch threshold as Elevated', () => {
    render(<ParMeter ratio={0.09} />);

    expect(screen.getByText('Elevated')).toBeInTheDocument();
  });

  it('classifies a ratio above 10% as Critical', () => {
    render(<ParMeter ratio={0.15} />);

    expect(screen.getByText('Critical')).toBeInTheDocument();
    expect(screen.getByText('15.00%')).toBeInTheDocument();
  });
});
