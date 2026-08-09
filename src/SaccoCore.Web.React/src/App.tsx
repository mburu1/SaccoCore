import { Route, Routes } from 'react-router-dom';
import { NavBar } from './components/layout/NavBar';
import { DashboardPage } from './pages/DashboardPage';
import { PortfolioAtRiskPage } from './pages/PortfolioAtRiskPage';
import { LoanAgingPage } from './pages/LoanAgingPage';
import { LoanSchedulePage } from './pages/LoanSchedulePage';
import './App.css';

function App() {
  return (
    <>
      <NavBar />
      <main>
        <Routes>
          <Route path="/" element={<DashboardPage />} />
          <Route path="/portfolio-at-risk" element={<PortfolioAtRiskPage />} />
          <Route path="/loan-aging" element={<LoanAgingPage />} />
          <Route path="/loan-schedule" element={<LoanSchedulePage />} />
        </Routes>
      </main>
    </>
  );
}

export default App;
