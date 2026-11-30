const endpoint = "/api/estudiantes";
const form = document.getElementById("student-form");
const rows = document.getElementById("student-list");
const message = document.getElementById("message");
const formTitle = document.getElementById("form-title");
const submitButton = document.getElementById("submit-button");
const cancelButton = document.getElementById("cancel-button");
const recordCount = document.getElementById("record-count");
let editingId = null;

async function request(url, options = {}) {
  const response = await fetch(url, {
    ...options,
    headers: {
      "Content-Type": "application/json",
      ...options.headers
    }
  });
  if (response.status === 204) return null;

  const text = await response.text();
  let result = null;
  if (text) {
    try {
      result = JSON.parse(text);
    } catch {
      result = null;
    }
  }
  if (!response.ok) {
    throw new Error(result?.error || result?.title || `La solicitud falló (${response.status}).`);
  }
  return result;
}

function showMessage(text, type = "success") {
  message.textContent = text;
  message.className = `message message-${type}`;
  message.hidden = !text;
}

function addCell(row, value) {
  const cell = document.createElement("td");
  cell.textContent = value;
  row.append(cell);
}

function renderStudents(students) {
  rows.replaceChildren();
  recordCount.textContent = `${students.length} ${students.length === 1 ? "estudiante" : "estudiantes"}`;
  if (students.length === 0) {
    const row = document.createElement("tr");
    const cell = document.createElement("td");
    cell.colSpan = 6;
    cell.className = "empty-cell";
    cell.textContent = "Todavía no hay estudiantes registrados.";
    row.append(cell);
    rows.append(row);
    return;
  }

  for (const student of students) {
    const row = document.createElement("tr");
    addCell(row, student.codigo);
    addCell(row, student.nombres);
    addCell(row, student.apellidos);
    addCell(row, student.correo);
    addCell(row, student.carrera);

    const actions = document.createElement("td");
    actions.className = "row-actions";
    const editButton = document.createElement("button");
    editButton.type = "button";
    editButton.className = "button button-small button-secondary";
    editButton.textContent = "Editar";
    editButton.addEventListener("click", () => editStudent(student));

    const deleteButton = document.createElement("button");
    deleteButton.type = "button";
    deleteButton.className = "button button-small button-danger";
    deleteButton.textContent = "Eliminar";
    deleteButton.addEventListener("click", () => deleteStudent(student));
    actions.append(editButton, deleteButton);
    row.append(actions);
    rows.append(row);
  }
}

async function loadStudents() {
  recordCount.textContent = "Cargando...";
  try {
    renderStudents(await request(endpoint));
  } catch (error) {
    recordCount.textContent = "No disponible";
    showMessage(error.message, "error");
  }
}

function editStudent(student) {
  editingId = student.id;
  for (const field of ["codigo", "nombres", "apellidos", "correo", "carrera"]) {
    form.elements[field].value = student[field];
  }
  formTitle.textContent = "Editar estudiante";
  submitButton.textContent = "Guardar cambios";
  cancelButton.hidden = false;
  showMessage(`Editando a ${student.nombres} ${student.apellidos}.`, "info");
  form.elements.codigo.focus();
  window.scrollTo({ top: 0, behavior: "smooth" });
}

async function deleteStudent(student) {
  if (!window.confirm(`¿Eliminar a ${student.nombres} ${student.apellidos}?`)) return;
  try {
    await request(`${endpoint}/${student.id}`, { method: "DELETE" });
    if (editingId === student.id) form.reset();
    showMessage("Estudiante eliminado correctamente.");
    await loadStudents();
  } catch (error) {
    showMessage(error.message, "error");
  }
}

form.addEventListener("submit", async (event) => {
  event.preventDefault();
  const student = Object.fromEntries(new FormData(form).entries());
  const url = editingId === null ? endpoint : `${endpoint}/${editingId}`;
  const method = editingId === null ? "POST" : "PUT";
  try {
    await request(url, { method, body: JSON.stringify(student) });
    form.reset();
    showMessage(method === "POST" ? "Estudiante registrado correctamente." : "Cambios guardados correctamente.");
    await loadStudents();
  } catch (error) {
    showMessage(error.message, "error");
  }
});

form.addEventListener("reset", () => {
  editingId = null;
  formTitle.textContent = "Registrar estudiante";
  submitButton.textContent = "Guardar estudiante";
  cancelButton.hidden = true;
});

document.getElementById("refresh-button").addEventListener("click", loadStudents);
loadStudents();
