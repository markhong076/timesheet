import { BrowserRouter, Routes, Route, Link } from "react-router-dom";
import SignUpPage from "./pages/SignUpPage";
import SignInPage from "./pages/SignInPage";
import TimesheetListPage from "./pages/TimesheetListPage";
import TimesheetDetailPage from "./pages/TimesheetDetailPage";

export default function App() {
  return (
    <BrowserRouter>
      <div className="max-w-6xl mx-auto p-4">
        <nav className="flex gap-4 mb-4">
          <Link to="/">Timesheets</Link>
          <Link to="/signup">Create User</Link>
          <Link to="/signin">Sign In</Link>
        </nav>
        <Routes>
          <Route path="/" element={<TimesheetListPage />} />
          <Route path="/signup" element={<SignUpPage />} />
          <Route path="/signin" element={<SignInPage />} />
          <Route path="/timesheets/:id" element={<TimesheetDetailPage />} />
        </Routes>
      </div>
    </BrowserRouter>
  );
}
