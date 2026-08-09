import { Bar, BarChart, CartesianGrid, Cell, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';
import type { LoanAgingBucket } from '../types/reports';
import { chrome, sequentialBlue } from '../theme/colors';

interface LoanAgingChartProps {
  data: LoanAgingBucket[];
}

// Aging buckets are an ordered severity progression (Current -> 90+ days), not distinct
// unrelated categories, so magnitude is encoded with one hue stepping light -> dark rather
// than the categorical palette.
const BUCKET_RAMP = [sequentialBlue[250], sequentialBlue[350], sequentialBlue[450], sequentialBlue[550], sequentialBlue[650]];

const currencyFormatter = new Intl.NumberFormat('en-US', { maximumFractionDigits: 0 });

export function LoanAgingChart({ data }: LoanAgingChartProps) {
  return (
    <ResponsiveContainer width="100%" height={320}>
      <BarChart data={data} margin={{ top: 8, right: 8, left: 0, bottom: 0 }}>
        <CartesianGrid vertical={false} stroke={chrome.gridline} />
        <XAxis dataKey="bucket" tick={{ fill: chrome.textMuted, fontSize: 12 }} axisLine={{ stroke: chrome.baseline }} tickLine={false} />
        <YAxis
          tick={{ fill: chrome.textMuted, fontSize: 12 }}
          axisLine={false}
          tickLine={false}
          tickFormatter={(value: number) => currencyFormatter.format(value)}
        />
        <Tooltip
          cursor={{ fill: chrome.pagePlane }}
          formatter={(value, _name, item) => [
            currencyFormatter.format(Number(value)),
            `Outstanding (${item.payload.loanCount} loan${item.payload.loanCount === 1 ? '' : 's'})`,
          ]}
          contentStyle={{ background: chrome.surface, border: `1px solid ${chrome.gridline}`, borderRadius: 6 }}
        />
        <Bar dataKey="amount" radius={[4, 4, 0, 0]}>
          {data.map((entry, index) => (
            <Cell key={entry.bucket} fill={BUCKET_RAMP[index % BUCKET_RAMP.length]} />
          ))}
        </Bar>
      </BarChart>
    </ResponsiveContainer>
  );
}
