document.getElementById("quiz-form").addEventListener("submit", function (event) {
    event.preventDefault(); 

    const form = event.target;
    const errorMessage = document.getElementById("error-message");
    const positions = ["pg", "sg", "sf", "pf", "c"];
    const votes = {};
    let allSelected = true;
    for (let i = 0; i < positions.length; i++) {
        const pos = positions[i];
        const selection = form[pos].value;
        if (selection === "") {
            allSelected = false;
        } else {
            votes[pos] = selection;
        }
    }
    if (!allSelected) 
        errorMessage.style.display = "block";
    else {
        errorMessage.style.display = "none";
        submitVoteToServer(votes);
    }
});
function submitVoteToServer(voteData) {
    console.log(voteData);
    console.log("Sending votes to server:", voteData);
    fetch('/api/vote', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(voteData)
    })
        .then(function (response) {
            if (response.ok) {
                alert("Your vote has been successfully recorded!");
                window.location.href = "results.html";
            }
            else 
                alert("The server encountered an error processing your vote.");
        })
        .catch(function (error) {
            console.error("Network error talking to server:", error);
            alert("Failed to connect to the server. Make sure your C# backend is running.");
        });
}