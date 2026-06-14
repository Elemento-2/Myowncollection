import { useEffect, useState } from "react";
import api from "../services/api"
import MusicCard from "../components/MusicCard";
import "../App.css"
export default function Dashboard(){
    const [music,setMusic] = useState([]);
    useEffect(()=>{
        api.get("/music")
        .then(r=>setMusic(r.data))
        .catch(e=>console.error(e))
    
    },[]);
    return(
        <div style={{padding:"40px"}}>
            <h2>Our Music</h2>
            <p>Loaded: {music.length}</p>

            <div className="grid">
            {music.map(m=>(
                
                <MusicCard key={m.id} entry={m}/>
                
            ))}
            </div>
            <button onClick={()=>window.location.href="/add"}>
            Add Music
            </button>

            <button onClick={()=>{
            localStorage.removeItem("token");
            window.location.href="/login";
            }}>
             Logout
            </button>
        </div>
    );


}
