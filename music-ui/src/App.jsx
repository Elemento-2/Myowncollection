import axios from "axios";
import Login from "./pages/Login";
import Register from "./pages/Register";
import AddEntry from "./pages/Addentry";
import EditEntry from "./pages/EditEntry";
import { BrowserRouter,Routes,Route } from "react-router-dom";
import Dashboard from "./pages/Dashboard";
import "./App.css";
export default function App(){
  return (
  <BrowserRouter>
  <Routes>
    <Route path="/" element={<Dashboard/>}/>
    <Route path="/login" element={<Login/>}/>
    <Route path="/register" element={<Register/>}/>
    <Route path="/dashboard" element={<Dashboard/>}/>
    <Route path="/add" element={<AddEntry/>}/>
    <Route path="/edit/:id" element={<EditEntry/>}/>
  </Routes>
  </BrowserRouter>
  );
}