/*window.onload = function () {
    let result = {};
    let step = 0;
    function showQuestion(questionNumber) {
        document.querySelector('.question').innerHTML = quiz[step]['q'];
        let answer = '';
        for (let key in quiz[step]['a']) {
            answer += <li data-v='${key}' class="answer-variant">${quiz[step]['a'][key]}</li>;
        }
        document.querySelector('.answer').innerHTML = answer;

    }

    document.onclick = function (event) {
        event.stopPropagation();
        if (event.target.div.contains('prod')) {
            // event.target.data
            event.target.dataset.v
                
            }
          
            
    }
} */