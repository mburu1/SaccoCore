// Validated default palette (light mode) from the dataviz skill's reference instance.
// Chart chrome & ink.
export const chrome = {
  surface: '#fcfcfb',
  pagePlane: '#f9f9f7',
  textPrimary: '#0b0b0b',
  textSecondary: '#52514e',
  textMuted: '#898781',
  gridline: '#e1e0d9',
  baseline: '#c3c2b7',
  border: 'rgba(11,11,11,0.10)',
  successText: '#006300',
} as const;

// Sequential blue ramp (light -> dark = low -> high magnitude). Used for the loan aging
// chart, since aging buckets are an ordered severity progression, not distinct categories.
export const sequentialBlue = {
  100: '#cde2fb',
  150: '#b7d3f6',
  200: '#9ec5f4',
  250: '#86b6ef',
  300: '#6da7ec',
  350: '#5598e7',
  400: '#3987e5',
  450: '#2a78d6',
  500: '#256abf',
  550: '#1c5cab',
  600: '#184f95',
  650: '#104281',
  700: '#0d366b',
} as const;

// Fixed status palette - never reused for series identity.
export const status = {
  good: '#0ca30c',
  warning: '#fab219',
  serious: '#ec835a',
  critical: '#d03b3b',
} as const;
