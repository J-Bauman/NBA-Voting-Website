window.onload = function () {
    loadRealResultsFromServer();
};
function loadRealResultsFromServer() {
    fetch('/api/results')
        .then(function (response) {
            return response.json(); 
        })
        .then(function (data) {
            displayResultsTable(data); 
        })
        .catch(function (error) {
            console.log("Error loading data from server:", error);
            document.getElementById("results-display").innerHTML = "<p style='color: red; font-weight: bold;'>Unable to load live statistics. Please make sure the server is running.</p>";
        });
}
function displayResultsTable(data) {
    let tableHtml = "<table border='1' style='width: 100%; border-collapse: collapse; background-color: white;'>";
    tableHtml += "<thead style='background-color: lightgray;'>";
    tableHtml += "<tr>";
    tableHtml += "<th style='padding: 12px; text-align: center;'>Position</th>";
    tableHtml += "<th style='padding: 12px; text-align: center;'>Player Name</th>";
    tableHtml += "<th style='padding: 12px; text-align: center;'>Votes</th>";
    tableHtml += "<th style='padding: 12px; text-align: center;'>Percentage</th>";
    tableHtml += "</tr>";
    tableHtml += "</thead>";
    tableHtml += "<tbody>";

    for (let i = 0; i < data.length; i++) {
        const positionGroup = data[i];
        const players = positionGroup.players;
        for (let j = 0; j < players.length; j++) {
            const player = players[j];
            tableHtml += "<tr>";
            if (j === 0) 
                tableHtml += "<td rowspan='" + players.length + "' style='padding: 10px; font-weight: bold; vertical-align: middle; background-color: #f9f9f9;'>" + positionGroup.position + "</td>";

            tableHtml += "<td style='padding: 10px;'> " + player.name + " </td>";
            tableHtml += "<td style='padding: 10px;'> " + player.votes + " </td>";
            tableHtml += "<td style='padding: 10px;'> " + player.percentage + "% </td>";
            tableHtml += "</tr>";
        }
    }
    tableHtml += "</tbody>";
    tableHtml += "</table>";
    document.getElementById("results-display").innerHTML = tableHtml;
}