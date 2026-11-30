const endpoint = "/api/cursos";
const form = document.getElementById("course-form");
const rows = document.getElementById("course-list");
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

function renderCourses(courses) {
  rows.replaceChildren();
  recordCount.textContent = `${courses.length} ${courses.length === 1 ? "curso" : "cursos"}`;
  if (courses.length === 0) {
    const row = document.createElement("tr");
    const cell = document.createElement("td");
    cell.colSpan = 5;
    cell.className = "empty-cell";
    cell.textContent = "Todavía no hay cursos registrados.";
    row.append(cell);
    rows.append(row);
    return;
  }

  for (const course of courses) {
    const row = document.createElement("tr");
    addCell(row, course.codigo);
    addCell(row, course.nombre);
    addCell(row, String(course.creditos));
    addCell(row, course.docente);

    const actions = document.createElement("td");
    actions.className = "row-actions";
    const editButton = document.createElement("button");
    editButton.type = "button";
    editButton.className = "button button-small button-secondary";
    editButton.textContent = "Editar";
    editButton.addEventListener("click", () => editCourse(course));

    const deleteButton = document.createElement("button");
    deleteButton.type = "button";
    deleteButton.className = "button button-small button-danger";
    deleteButton.textContent = "Eliminar";
    deleteButton.addEventListener("click", () => deleteCourse(course));
    actions.append(editButton, deleteButton);
    row.append(actions);
    rows.append(row);
  }
}

async function loadCourses() {
  recordCount.textContent = "Cargando...";
  try {
    renderCourses(await request(endpoint));
  } catch (error) {
    recordCount.textContent = "No disponible";
    showMessage(error.message, "error");
  }
}

function editCourse(course) {
  editingId = course.id;
  for (const field of ["codigo", "nombre", "creditos", "docente"]) {
    form.elements[field].value = course[field];
  }
  formTitle.textContent = "Editar curso";
  submitButton.textContent = "Guardar cambios";
  cancelButton.hidden = false;
  showMessage(`Editando ${course.nombre}.`, "info");
  form.elements.codigo.focus();
  window.scrollTo({ top: 0, behavior: "smooth" });
}

async function deleteCourse(course) {
  if (!window.confirm(`¿Eliminar el curso "${course.nombre}"?`)) return;
  try {
    await request(`${endpoint}/${course.id}`, { method: "DELETE" });
    if (editingId === course.id) form.reset();
    showMessage("Curso eliminado correctamente.");
    await loadCourses();
  } catch (error) {
    showMessage(error.message, "error");
  }
}

form.addEventListener("submit", async (event) => {
  event.preventDefault();
  const course = Object.fromEntries(new FormData(form).entries());
  course.creditos = Number(course.creditos);
  const url = editingId === null ? endpoint : `${endpoint}/${editingId}`;
  const method = editingId === null ? "POST" : "PUT";
  try {
    await request(url, { method, body: JSON.stringify(course) });
    form.reset();
    showMessage(method === "POST" ? "Curso registrado correctamente." : "Cambios guardados correctamente.");
    await loadCourses();
  } catch (error) {
    showMessage(error.message, "error");
  }
});

form.addEventListener("reset", () => {
  editingId = null;
  formTitle.textContent = "Registrar curso";
  submitButton.textContent = "Guardar curso";
  cancelButton.hidden = true;
});

document.getElementById("refresh-button").addEventListener("click", loadCourses);
loadCourses();
