function updateClock() {
    const now = new Date();

    // Use Philippines time explicitly
    const optionsTime = {
        timeZone: 'Asia/Manila',
        hour: '2-digit',
        minute: '2-digit',
        second: '2-digit',
        hour12: true
    };

    const optionsDate = {
        timeZone: 'Asia/Manila',
        year: 'numeric',
        month: 'long',
        day: 'numeric',
        weekday: 'long'
    };

    document.getElementById("clock").textContent =
        now.toLocaleTimeString('en-PH', optionsTime);

    document.getElementById("date").textContent =
        now.toLocaleDateString('en-PH', optionsDate);
}

setInterval(updateClock, 1000);
updateClock();a

function toggleMenu() {
    const menu = document.getElementById("adminMenu");
    if (menu) menu.classList.toggle("open");
}
document.addEventListener("DOMContentLoaded", function () {

    const nameInput = document.querySelector('input[name="StudentName"]');
    const idInput = document.querySelector('input[name="StudentId"]');

    // When pressing ENTER in Name field → move to ID
    nameInput.addEventListener("keydown", function (e) {
        if (e.key === "Enter") {
            e.preventDefault(); // stop form submit
            idInput.focus();    // move cursor
        }
    });

    // Optional: prevent Enter from submitting in ID field too
    idInput.addEventListener("keydown", function (e) {
        if (e.key === "Enter") {
            e.preventDefault(); // stop accidental submit
        }
    });

});
<script>
const nameInput = document.getElementById('StudentName');
const suggestionsBox = document.getElementById('nameSuggestions');

nameInput.addEventListener('input', async () => {
    const term = nameInput.value;
    if(term.length < 2) {
        suggestionsBox.style.display = 'none';
        return;
    }

    const response = await fetch(`/Index?handler=Names&term=${encodeURIComponent(term)}`);
    const names = await response.json();

    suggestionsBox.innerHTML = '';
    if(names.length > 0) {
        names.forEach(name => {
            const div = document.createElement('div');
            div.textContent = name;
            div.addEventListener('click', () => {
                nameInput.value = name;
                suggestionsBox.style.display = 'none';
            });
            suggestionsBox.appendChild(div);
        });
        suggestionsBox.style.display = 'block';
    } else {
        suggestionsBox.style.display = 'none';
    }
});

// Hide dropdown when clicking outside
document.addEventListener('click', e => {
    if(!nameInput.contains(e.target) && !suggestionsBox.contains(e.target)) {
        suggestionsBox.style.display = 'none';
    }
});
</script>