const API = "/api";

// redirect if not logged in
if (!localStorage.getItem("token") && location.pathname.includes("music.html")) {
    window.location.href = "Index.html";
}

// LOGIN
async function login() {
    const res = await fetch(`${API}/auth/login`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
            username: document.getElementById("username").value,
            password: document.getElementById("password").value
        })
    });

    if (!res.ok) {
        alert("Login failed");
        return;
    }

    const data = await res.json();
    localStorage.setItem("token", data.token);

    window.location.href = "music.html";
}

// LOAD MUSIC
async function loadMusic() {
    const res = await fetch(`${API}/music`, {
        headers: auth()
    });

    const music = await res.json();
    musicList.innerHTML = "";

    music.forEach(m => {
        const div = document.createElement("div");
        div.className = "card";

        div.innerHTML = `
        <strong>${m.title}</strong> — ${m.artist} (${m.rating}/10)
        <div>${m.album}</div>

        <button class="secondary edit">Edit</button>
        <button class="secondary delete">Delete</button>
        <button class="secondary ai-btn">AI Review</button>

        <div class="ai"></div>
    `;

        // AI REVIEW
        div.querySelector(".ai-btn").onclick = async () => {
            const ai = div.querySelector(".ai");
            ai.textContent = "Generating…";

            const res = await fetch(`${API}/music/${m.id}/ai-review`, {
                method: "POST",
                headers: auth()
            });

            const data = await res.json();
            ai.textContent = data.review;
        };

        // DELETE
        div.querySelector(".delete").onclick = async () => {
            await fetch(`${API}/music/${m.id}`, {
                method: "DELETE",
                headers: auth()
            });
            loadMusic();
        };

        // EDIT (quick & dirty prompt-based)
        div.querySelector(".edit").onclick = async () => {
            const newRating = prompt("New rating (1–10):", m.rating);
            const newComment = prompt("New comment:", m.comment ?? "");

            if (newRating === null) return;

            await fetch(`${API}/music/${m.id}`, {
                method: "PUT",
                headers: {
                    ...auth(),
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    rating: Number(newRating),
                    comment: newComment
                })
            });

            loadMusic();
        };

        musicList.appendChild(div);
    });

    
}

// ADD MUSIC
async function addMusic() {
    await fetch(`${API}/music`, {
        method: "POST",
        headers: {
            ...auth(),
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            title: title.value,
            artist: artist.value,
            album: album.value,
            rating: Number(rating.value),
            comment: comment.value
        })
    });

    loadMusic();
}
async function register() {
    const res = await fetch(`${API}/auth/register`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
            username: document.getElementById("username").value,
            password: document.getElementById("password").value
        })
    });

    if (!res.ok) {
        alert("Registration failed");
        return;
    }

    alert("Registered! Please log in.");
    window.location.href = "Index.html";
}

// AUTH HEADER (always fresh token)
function auth() {
    return {
        "Authorization": `Bearer ${localStorage.getItem("token")}`
    };
}

// auto-load music page
if (localStorage.getItem("token") && location.pathname.includes("music.html")) {
    loadMusic();
}
