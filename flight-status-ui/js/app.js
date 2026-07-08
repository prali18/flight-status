document.getElementById('search-form').addEventListener('submit', async (e) => {
    e.preventDefault();

    const flightNumber = document.getElementById('flight-number').value.trim();
    const date = document.getElementById('flight-date').value;

    hideAllResults();
    showLoading(true);

    try {
        const url = `/flights/status?flightNumber=${encodeURIComponent(flightNumber)}&date=${encodeURIComponent(date)}`;
        const response = await fetch(url);

        if (!response.ok) {
            const errorData = await response.json();
            throw new Error(errorData.error || `Request failed with status ${response.status}`);
        }

        const data = await response.json();
        displayResult(data);
    } catch (error) {
        displayError(error.message);
    } finally {
        showLoading(false);
    }
});

function displayResult(data) {
    if (data.status === 4) {
        displayUnknown(data.message || 'No flight status data available.');
        return;
    }

    const statusMap = {
        0: { label: 'On Time', cssClass: 'status-ontime' },
        1: { label: 'Delayed', cssClass: 'status-delayed' },
        2: { label: 'Cancelled', cssClass: 'status-cancelled' },
        3: { label: 'Diverted', cssClass: 'status-diverted' },
        4: { label: 'Unknown', cssClass: 'status-unknown' }
    };

    const statusInfo = statusMap[data.status] || statusMap[4];

    document.getElementById('result-flight').textContent = data.flightNumber;

    const badge = document.getElementById('result-status');
    badge.textContent = statusInfo.label;
    badge.className = `status-badge ${statusInfo.cssClass}`;

    document.getElementById('scheduled-departure').textContent = formatDateTime(data.scheduledDeparture);
    document.getElementById('actual-departure').textContent = formatDateTime(data.actualDeparture);
    document.getElementById('scheduled-arrival').textContent = formatDateTime(data.scheduledArrival);
    document.getElementById('actual-arrival').textContent = formatDateTime(data.actualArrival);
    document.getElementById('last-updated').textContent = formatDateTime(data.lastUpdatedUtc);

    showExtraDetails(data);

    document.getElementById('result-card').classList.remove('hidden');
}

function showExtraDetails(data) {
    const extraSection = document.getElementById('extra-details');
    let hasExtras = false;

    if (data.terminal) {
        document.getElementById('terminal-value').textContent = data.terminal;
        document.getElementById('detail-terminal').classList.remove('hidden');
        hasExtras = true;
    }

    if (data.gate) {
        document.getElementById('gate-value').textContent = data.gate;
        document.getElementById('detail-gate').classList.remove('hidden');
        hasExtras = true;
    }

    if (data.delayReason) {
        document.getElementById('delay-value').textContent = data.delayReason;
        document.getElementById('detail-delay').classList.remove('hidden');
        hasExtras = true;
    }

    if (hasExtras) {
        extraSection.classList.remove('hidden');
    }
}

function displayError(message) {
    document.getElementById('error-message').textContent = message;
    document.getElementById('error-state').classList.remove('hidden');
}

function displayUnknown(message) {
    document.getElementById('unknown-message').textContent = message;
    document.getElementById('unknown-state').classList.remove('hidden');
}

function hideAllResults() {
    document.getElementById('result-card').classList.add('hidden');
    document.getElementById('error-state').classList.add('hidden');
    document.getElementById('unknown-state').classList.add('hidden');
    document.getElementById('extra-details').classList.add('hidden');
    document.getElementById('detail-terminal').classList.add('hidden');
    document.getElementById('detail-gate').classList.add('hidden');
    document.getElementById('detail-delay').classList.add('hidden');
}

function showLoading(show) {
    const loading = document.getElementById('loading');
    if (show) {
        loading.classList.remove('hidden');
    } else {
        loading.classList.add('hidden');
    }
}

function formatDateTime(isoString) {
    if (!isoString) return '-';
    const date = new Date(isoString);
    return date.toLocaleString('en-GB', {
        day: '2-digit',
        month: 'short',
        year: 'numeric',
        hour: '2-digit',
        minute: '2-digit',
        timeZoneName: 'short'
    });
}
