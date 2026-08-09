interface StatTileProps {
  label: string;
  value: string;
  caption?: string;
}

export function StatTile({ label, value, caption }: StatTileProps) {
  return (
    <div className="stat-tile">
      <span className="stat-tile__label">{label}</span>
      <span className="stat-tile__value">{value}</span>
      {caption && <span className="stat-tile__caption">{caption}</span>}
    </div>
  );
}
