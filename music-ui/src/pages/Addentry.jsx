import { useState } from "react";
import api from "../services/api";
export default function AddEntry(){
    const [title,setTitle]=useState("");
    const [artist,setArtist]=useState("");
    const [album,setAlbum]=useState("");
    const [rating,setRating]=useState("");

    const submit = async e=>{
        e.preventDefault();
        await api.post("/music",{
            title,
            artist,
            album,
            rating: parseInt(rating)
        });
        window.location.href='/';
    };

    return(
         <form onSubmit={submit}>
      <h2>Add Entry</h2>

      <input placeholder="Title"
        value={title}
        onChange={e=>setTitle(e.target.value)}
      />

      <input placeholder="Artist"
        value={artist}
        onChange={e=>setArtist(e.target.value)}
      />

      <input placeholder="Album"
        value={album}
        onChange={e=>setAlbum(e.target.value)}
      />

      <input placeholder="Rating"
        value={rating}
        onChange={e=>setRating(e.target.value)}
      />

      <button>Add</button>
    </form>
    );
}