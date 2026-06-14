import { useState } from "react";
import api from "../services/api";

export default function Register(){
    const [username,setUsername]=useState("");
    const [password,setPassword]=useState("");
    const submit = async e=>{
        e.preventDefault();
        await api.post("/auth/register",{
            username,
            password
        });
        window.location.href="/login";
    };
    return (
        <form onSubmit={submit}>
            <h2>Register</h2>
            <input placeholder="username"
            onChange={e=>setUsername(e.target.value)}
            />
            <input type="password"
            placeholder="password"
            onChange={e=>setPassword(e.target.value)}
            />
            <button>register</button>
        

         </form>
    );
}