import { status } from '../theme/colors';

// Standard microfinance rules-of-thumb for Portfolio-at-Risk severity tiers.
const THRESHOLDS = [
  { max: 0.05, color: status.good, label: 'Good' },
  { max: 0.075, color: status.warning, label: 'Watch' },
  { max: 0.1, color: status.serious, label: 'Elevated' },
  { max: Infinity, color: status.critical, label: 'Critical' },
];

function classify(ratio: number) {
  return THRESHOLDS.find((tier) => ratio <= tier.max) ?? THRESHOLDS[THRESHOLDS.length - 1];
}

interface ParMeterProps {
  /** Ratio in the 0..1 range (e.g. 0.08 = 8%). */
  ratio: number;
}

// A single ratio measured against a limit is a meter, not a two-slice pie - see the dataviz
// skill's choosing-a-form guidance. The fill uses the same status ramp as the tier label
// (icon-equivalent color + text pairing), never color alone.
export function ParMeter({ ratio }: ParMeterProps) {
  const scaleMax = Math.max(0.2, ratio * 1.2);
  const fillPercent = Math.min(100, (ratio / scaleMax) * 100);
  const tier = classify(ratio);

  return (
    <div className="par-meter">
      <div className="par-meter__header">
        <span className="par-meter__value" style={{ color: tier.color }}>
          {(ratio * 100).toFixed(2)}%
        </span>
        <span className="par-meter__tier" style={{ color: tier.color }}>
          {tier.label}
        </span>
      </div>
      <div className="par-meter__track">
        <div className="par-meter__fill" style={{ width: `${fillPercent}%`, background: tier.color }} />
      </div>
      <div className="par-meter__scale">
        <span>0%</span>
        <span>{(scaleMax * 100).toFixed(0)}%</span>
      </div>
    </div>
  );
}
