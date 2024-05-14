document.addEventListener("DOMContentLoaded", function () {
    const sheet = document.createElement('style');
    const rangeInputs = document.querySelectorAll('.range input') as NodeListOf<HTMLInputElement>;
    const prefs = ['webkit-slider-runnable-track', 'moz-range-track', 'ms-track'];

    document.body.appendChild(sheet);

    const getTrackStyle = function (el: HTMLInputElement): string {
        const curVal = parseInt(el.value);
        const val = (curVal - 1) * 16.666666667;
        let style = '';

        // Set active label
        const rangeLabels = document.querySelectorAll('.range-labels li');
        rangeLabels.forEach(label => {
            label.classList.remove('active', 'selected');
        });

        const curLabel = document.querySelector('.range-labels li:nth-child(' + curVal + ')');
        if (curLabel) {
            curLabel.classList.add('active', 'selected');
            let prevSibling = curLabel.previousElementSibling;
            while (prevSibling) {
                if (prevSibling instanceof HTMLElement) {
                    prevSibling.classList.add('selected');
                }
                prevSibling = prevSibling.previousElementSibling;
            }
        }

        // Change background gradient
        prefs.forEach(pref => {
            style += `.range {background: linear-gradient(to right, #37adbf 0%, #37adbf ${val}%, #fff ${val}%, #fff 100%)}`;
            style += `.range input::-${pref} {background: linear-gradient(to right, #37adbf 0%, #37adbf ${val}%, #b2b2b2 ${val}%, #b2b2b2 100%)}`;
        });

        return style;
    }

    rangeInputs.forEach(input => {
        input.addEventListener('input', function () {
            sheet.textContent = getTrackStyle(this as HTMLInputElement);
        });
    });

    // Change input value on label click
    const rangeLabels = document.querySelectorAll('.range-labels li');
    rangeLabels.forEach((label, index) => {
        label.addEventListener('click', function () {
            const input = document.querySelector('.range input') as HTMLInputElement;
            if (input) {
                input.value = (index + 1).toString();
                input.dispatchEvent(new Event('input'));
            }
        });
    });
});
