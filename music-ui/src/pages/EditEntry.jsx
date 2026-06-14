import { useEffect,useState } from "react";
import { useParams } from "react-router-dom";
import api from "../services/api";

export default function EditEntry(){

  const { id } = useParams();

  const [title,setTitle]=useState("");
  const [artist,setArtist]=useState("");
  const [album,setAlbum]=useState("");
  const [rating,setRating]=useState("");

  // load ONE entry
  useEffect(()=>{
    api.get(`/music/${id}`)
       .then(r=>{
         setTitle(r.data.title);
         setArtist(r.data.artist);
         setAlbum(r.data.album);
         setRating(r.data.rating);
       })
       .catch(e=>console.log(e));
  },[id]);

  const submit = async e=>{
    e.preventDefault();

    await api.put(`/music/${id}`,{
      title,
      artist,
      album,
      rating: parseInt(rating)
    });

    window.location.href="/dashboard";
  };

  return(
    <form onSubmit={submit}>
      <h2>Edit Entry</h2>

      <input value={title}
        onChange={e=>setTitle(e.target.value)}
      />

      <input value={artist}
        onChange={e=>setArtist(e.target.value)}
      />

      <input value={album}
        onChange={e=>setAlbum(e.target.value)}
      />

      <input value={rating}
        onChange={e=>setRating(e.target.value)}
      />

      <button type="submit">Save</button>
    </form>
  );
}