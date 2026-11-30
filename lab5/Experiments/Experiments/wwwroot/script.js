let myChart = null;

document.getElementById('experimentButton').addEventListener('click', async () => {
    const button = document.getElementById('experimentButton');
    
    try {
        button.disabled = true;
        button.textContent = 'Loading...';
        
        const repetitions = document.getElementById('repetitions').value;
        const experimentType = document.querySelector('input[name="experimentType"]:checked').value;

        const response = await fetch(`/api/experiment/run?repetitions=${repetitions}&type=${experimentType}`);
        if (!response.ok) {
            console.error('Network response was not ok');
        }
        const data = await response.json();

        console.log('Server response:', data);

        if (!data || !data.title || !data.structPoints || !data.classPoints) {
            console.error('Invalid data structure');
        }

        const chartData = {
            title: data.title,
            series: [
                {
                    name: 'Struct',
                    data: data.structPoints.map(point => [point.fieldsCount, point.averageTime])
                },
                {
                    name: 'Class',
                    data: data.classPoints.map(point => [point.fieldsCount, point.averageTime])
                }
            ]
        };

        renderChart(chartData);
    } catch (error) {
        console.error('Error:', error);
    } finally {
        button.disabled = false;
        button.textContent = 'Experiment';
    }
});

function renderChart(chartData) {
    const canvas = document.getElementById('myChart');
    const ctx = canvas.getContext('2d');

    if (myChart) {
        myChart.destroy();
    }

    myChart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: chartData.series[0].data.map(point => point[0]),
            datasets: chartData.series.map(series => ({
                label: series.name,
                data: series.data.map(point => point[1]),
                borderColor: series.name === 'Struct' ? 'blue' : 'red',
                fill: false
            }))
        },
        options: {
            responsive: true,
            plugins: {
                title: {
                    display: true,
                    text: chartData.title
                }
            },
            scales: {
                x: {
                    title: {
                        display: true,
                        text: 'Fields Count'
                    }
                },
                y: {
                    title: {
                        display: true,
                        text: 'Average Time'
                    }
                }
            }
        }
    });
}