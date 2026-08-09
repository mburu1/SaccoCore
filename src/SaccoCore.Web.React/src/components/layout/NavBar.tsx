import { NavLink } from 'react-router-dom';

export function NavBar() {
  return (
    <header className="nav-bar">
      <h1>SaccoCore Reporting Dashboard</h1>
      <nav>
        <NavLink to="/" end>
          Dashboard
        </NavLink>
        <NavLink to="/portfolio-at-risk">Portfolio at Risk</NavLink>
        <NavLink to="/loan-aging">Loan Aging</NavLink>
        <NavLink to="/loan-schedule">Loan Schedule</NavLink>
      </nav>
    </header>
  );
}
