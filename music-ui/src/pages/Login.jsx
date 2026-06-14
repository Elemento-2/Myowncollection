import { useState } from "react";
import api from "../services/api";
export default function Login(){
    const [username,setUsername]=useState("");
    const [password,setPassword]=useState("");
    const submit = async e=>{
        e.preventDefault();
        const res = await api.post("/auth/login",{
            username,
            password
        });
        localStorage.setItem("token", res.data.token);
        window.location.href="/dashboard"
    };
    return (
        <form onSubmit={submit}>
            <h2>login</h2>
            <input placeholder="usename"
            onChange={e=>setUsername(e.target.value)}
            />
            <input type="password"
            placeholder="password"
            onChange={e=>setPassword(e.target.value)}
            />
            <button>Login</button>


         </form>
    );
}