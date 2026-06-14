import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import api from "../services/api";

export default function MusicCard({ entry }) {

  const [img, setImg] = useState(null);
  const navigate = useNavigate();


  useEffect(() => {
    api.get(`/music/art?artist=${entry.artist}&album=${entry.album}`)
       .then(r => setImg(r.data))
       .catch(e => console.log(e));
  }, []);

  return (
    <div className="card">

      {img && (
        <img
          src={img}
          style={{ width: "100%", borderRadius: "10px" }}
        />
      )}

      <h3>{entry.title}</h3>
      <p>{entry.artist}</p>
      <p>{entry.album}</p>
      <button onClick={()=>{
      navigate(`/edit/${entry.id}`);
      }}>
      Edit
      </button>

    </div>
  );
}