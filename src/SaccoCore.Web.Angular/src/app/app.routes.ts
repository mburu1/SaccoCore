import { Routes } from '@angular/router';
import { MemberList } from './features/members/member-list/member-list';
import { LoanList } from './features/loans/loan-list/loan-list';
import { LoanApplication } from './features/loans/loan-application/loan-application';
import { LoanWorkspace } from './features/loans/loan-workspace/loan-workspace';
import { GuarantorCapacity } from './features/guarantors/guarantor-capacity/guarantor-capacity';
import { SavingsList } from './features/savings/savings-list/savings-list';

export const routes: Routes = [
  { path: 'members', component: MemberList },
  { path: 'loans', component: LoanList },
  { path: 'loans/apply', component: LoanApplication },
  { path: 'loans/:id', component: LoanWorkspace },
  { path: 'guarantors', component: GuarantorCapacity },
  { path: 'savings', component: SavingsList },
  { path: '', redirectTo: 'members', pathMatch: 'full' },
];
