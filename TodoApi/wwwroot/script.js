const api = axios.create({
    baseURL: ""
});

async function carregarTodos() {

    const resposta = await api.get("/todoitems");

    renderizarLista(resposta.data);
}

async function criarTodo() {

    const nome = document.getElementById("nome").value.trim();

    if (!nome) {
        alert("Digite um nome.");
        return;
    }

    await api.post("/todoitems", {
        name: nome,
        isComplete: false,
        deadline: "2027-12-31T23:59:59",
        studentId: 2
    });

    document.getElementById("nome").value = "";

    await carregarTodos();
}

async function excluirTodo(id) {

    await api.delete(`/todoitems/${id}`);

    await carregarTodos();
}

function renderizarLista(todos) {

    const lista = document.getElementById("lista");

    lista.innerHTML = "";

    todos.forEach(todo => {

        const nomeSeguro = todo.name.replace(/'/g, "\\'");

        lista.innerHTML +=
            `
            <li id="todo-${todo.id}">
                <div>
                    <strong>${todo.name}</strong>
                    ${todo.isComplete ? "✅" : "❌"}
                </div>

                <div>
                    <b>Deadline:</b>
                    ${new Date(todo.deadline).toLocaleString("pt-BR")}
                </div>

                <div>
                    <b>Aluno:</b>
                    ${todo.studentId}
                </div>

                <button onclick="
                    mostrarEdicao(
                        ${todo.id},
                        '${nomeSeguro}',
                        ${todo.isComplete},
                        '${todo.deadline}',
                        ${todo.studentId}
                    )
                ">
                    Alterar
                </button>

                <button onclick="excluirTodo(${todo.id})">
                    Excluir
                </button>
            </li>
        `;
    });
}

function mostrarEdicao(
    id,
    nomeAtual,
    concluidaAtual,
    deadlineAtual,
    studentIdAtual
) {

    const item = document.getElementById(`todo-${id}`);

    item.innerHTML = `
        <label>Nome:</label>
        <input
            type="text"
            id="edit-nome-${id}"
            value="${nomeAtual}"
        >

        <br>

        <label>Concluída:</label>
        <input
            type="checkbox"
            id="edit-complete-${id}"
            ${concluidaAtual ? "checked" : ""}
        >

        <br>

        <label>Deadline:</label>
        <input
            type="datetime-local"
            id="edit-deadline-${id}"
            value="${deadlineAtual ? deadlineAtual.substring(0, 16) : ''}"
        >

        <br>

        <label>Aluno:</label>
        <input
            type="number"
            id="edit-student-${id}"
            value="${studentIdAtual}"
        >

        <br>

        <button onclick="salvarEdicao(${id})">
            Salvar
        </button>

        <button onclick="carregarTodos()">
            Cancelar
        </button>
    `;
}

async function salvarEdicao(id) {

    const nome = document.getElementById(`edit-nome-${id}`).value;
    const concluida = document.getElementById(`edit-complete-${id}`).checked;
    const deadline = document.getElementById(`edit-deadline-${id}`).value;
    const studentId = parseInt(
        document.getElementById(`edit-student-${id}`).value
    );

    await api.patch(`/todoitems/${id}`, {
        name: nome,
        isComplete: concluida,
        deadline: deadline,
        studentId: studentId
    });

    await carregarTodos();
}

carregarTodos();