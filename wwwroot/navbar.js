window.onload = function () {
    // 1. Load shared dynamic navigation header
    const headerContainer = document.getElementById("header-container");
    if (headerContainer) {
        headerContainer.innerHTML = `
            <div style="background-color: black; color: white; padding: 15px; text-align: center;">
                <h1>Top 5 NBA Players of the Season</h1>
                <p>The Official Voting Platform for the Season's Best Players</p>
                <ul style="list-style-type: none; padding: 0; margin: 10px;">
                    <li style="display: inline; margin: 0 10px;"><a id="nav-index" href="index.html" style="color: white; text-decoration: none; padding: 5px;">Home</a></li>
                    <li style="display: inline; margin: 0 10px;"><a id="nav-about" href="about.html" style="color: white; text-decoration: none; padding: 5px;">About</a></li>
                    <li style="display: inline; margin: 0 10px;"><a id="nav-quiz" href="quiz.html" style="color: white; text-decoration: none; padding: 5px;">Quiz</a></li>
                    <li style="display: inline; margin: 0 10px;"><a id="nav-results" href="results.html" style="color: white; text-decoration: none; padding: 5px;">Results</a></li>
                </ul>
            </div>
        `;
    }
    // 2. Dynamic active navigation highlight
    const currentUrl = window.location.href;
    if (currentUrl.includes("index.html") || currentUrl.endsWith("/")) {
        const activeLink = document.getElementById("nav-index");
        if (activeLink)
            activeLink.style.backgroundColor = "orange";
    }
    else if (currentUrl.includes("quiz.html")) {
        const activeLink = document.getElementById("nav-quiz");
        if (activeLink)
            activeLink.style.backgroundColor = "orange";
    }
    else if (currentUrl.includes("results.html")) {
        const activeLink = document.getElementById("nav-results");
        if (activeLink)
            activeLink.style.backgroundColor = "orange";
    }
    else if (currentUrl.includes("about.html")) {
        const activeLink = document.getElementById("nav-about");
        if (activeLink)
            activeLink.style.backgroundColor = "orange";
    }
    // 3. Load shared dynamic footer
    const footerContainer = document.getElementById("footer-container");
    if (footerContainer) {
        footerContainer.innerHTML = `
            <div style="background-color: black; color: gray; padding: 10px; text-align: center; margin-top: 30px; font-size: 15px;">
                <p>Built with HTML, CSS, JavaScript & C# .NET Minimal API</p>
            </div>
        `;
    }
    // 4. Display connection date and time (English Format)
    const timeContainer = document.getElementById("connection-time");
    if (timeContainer) {
        const now = new Date();
        const dateStr = now.toLocaleDateString('en-US');
        const timeStr = now.toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit' });
        timeContainer.innerHTML = dateStr + " at " + timeStr;
    }
};