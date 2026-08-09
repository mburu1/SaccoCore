import { CartesianGrid, Line, LineChart, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';
import type { AmortizationScheduleEntry } from '../types/loans';
import { chrome, sequentialBlue } from '../theme/colors';

interface OutstandingBalanceChartProps {
  data: AmortizationScheduleEntry[];
}

const currencyFormatter = new Intl.NumberFormat('en-US', { maximumFractionDigits: 0 });

// Single series (outstanding balance over time) - one hue, no legend needed since the chart
// title in the page already names the series.
export function OutstandingBalanceChart({ data }: OutstandingBalanceChartProps) {
  return (
    <ResponsiveContainer width="100%" height={320}>
      <LineChart data={data} margin={{ top: 8, right: 16, left: 0, bottom: 0 }}>
        <CartesianGrid vertical={false} stroke={chrome.gridline} />
        <XAxis
          dataKey="installmentNumber"
          tick={{ fill: chrome.textMuted, fontSize: 12 }}
          axisLine={{ stroke: chrome.baseline }}
          tickLine={false}
          label={{ value: 'Installment', position: 'insideBottom', offset: -2, fill: chrome.textMuted, fontSize: 12 }}
        />
        <YAxis
          tick={{ fill: chrome.textMuted, fontSize: 12 }}
          axisLine={false}
          tickLine={false}
          tickFormatter={(value: number) => currencyFormatter.format(value)}
        />
        <Tooltip
          cursor={{ stroke: chrome.baseline, strokeWidth: 1 }}
          formatter={(value) => [currencyFormatter.format(Number(value)), 'Outstanding Balance']}
          labelFormatter={(label) => `Installment #${label}`}
          contentStyle={{ background: chrome.surface, border: `1px solid ${chrome.gridline}`, borderRadius: 6 }}
        />
        <Line
          type="monotone"
          dataKey="outstandingBalance"
          stroke={sequentialBlue[450]}
          strokeWidth={2}
          dot={false}
          activeDot={{ r: 5 }}
        />
      </LineChart>
    </ResponsiveContainer>
  );
}
