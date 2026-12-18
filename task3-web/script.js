// Ключ для збереження списку завдань у браузері.
const STORAGE_KEY = 'task-manager-items';

const form = document.querySelector('#task-form');
const titleInput = document.querySelector('#task-title');
const priorityInput = document.querySelector('#task-priority');
const dueDateInput = document.querySelector('#task-due-date');
const titleError = document.querySelector('#title-error');
const dateError = document.querySelector('#date-error');
const formMessage = document.querySelector('#form-message');
const taskList = document.querySelector('#task-list');
const taskCount = document.querySelector('#task-count');
const emptyState = document.querySelector('#empty-state');
const filterButtons = document.querySelectorAll('.filter-button');

const priorityLabels = {
  high: 'Високий',
  medium: 'Середній',
  low: 'Низький',
};

let tasks = loadTasks();
let activeFilter = 'all';

// Дата для поля вводу встановлюється за локальним календарем.
const today = new Date();
const localToday = [
  today.getFullYear(),
  String(today.getMonth() + 1).padStart(2, '0'),
  String(today.getDate()).padStart(2, '0'),
].join('-');
dueDateInput.min = localToday;

function loadTasks() {
  try {
    const storedTasks = JSON.parse(localStorage.getItem(STORAGE_KEY) || '[]');
    if (!Array.isArray(storedTasks)) {
      return [];
    }

    return storedTasks.filter((task) =>
      task &&
      typeof task.id === 'string' &&
      typeof task.title === 'string' &&
      typeof task.dueDate === 'string' &&
      ['high', 'medium', 'low'].includes(task.priority) &&
      typeof task.completed === 'boolean'
    );
  } catch (error) {
    console.error('Не вдалося завантажити завдання з localStorage.', error);
    return [];
  }
}

function saveTasks() {
  try {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(tasks));
    formMessage.textContent = '';
    return true;
  } catch (error) {
    console.error('Не вдалося зберегти завдання в localStorage.', error);
    formMessage.textContent = 'Не вдалося зберегти зміни. Перевірте доступне місце у браузері.';
    return false;
  }
}

function formatDate(dateString) {
  const [year, month, day] = dateString.split('-').map(Number);
  return new Intl.DateTimeFormat('uk-UA', {
    day: 'numeric',
    month: 'short',
  }).format(new Date(year, month - 1, day));
}

function renderTasks() {
  const visibleTasks = tasks.filter((task) => {
    if (activeFilter === 'active') return !task.completed;
    if (activeFilter === 'completed') return task.completed;
    return true;
  });

  taskList.replaceChildren();
  taskCount.textContent = String(tasks.filter((task) => !task.completed).length);
  emptyState.hidden = visibleTasks.length > 0;

  visibleTasks.forEach((task) => {
    const item = document.createElement('li');
    item.className = `task-item${task.completed ? ' is-completed' : ''}`;

    const checkbox = document.createElement('input');
    checkbox.className = 'task-toggle';
    checkbox.type = 'checkbox';
    checkbox.checked = task.completed;
    checkbox.setAttribute('aria-label', `Позначити «${task.title}» як виконане`);
    checkbox.addEventListener('change', () => toggleTask(task.id));

    const content = document.createElement('div');
    content.className = 'task-content';

    const title = document.createElement('p');
    title.className = 'task-title';
    title.textContent = task.title;

    const meta = document.createElement('div');
    meta.className = 'task-meta';

    const priority = document.createElement('span');
    priority.className = `priority priority-${task.priority}`;
    priority.textContent = priorityLabels[task.priority];

    const deadline = document.createElement('span');
    deadline.textContent = `До ${formatDate(task.dueDate)}`;

    meta.append(priority, deadline);
    content.append(title, meta);

    const deleteButton = document.createElement('button');
    deleteButton.className = 'delete-button';
    deleteButton.type = 'button';
    deleteButton.textContent = '×';
    deleteButton.setAttribute('aria-label', `Видалити завдання «${task.title}»`);
    deleteButton.addEventListener('click', () => deleteTask(task.id));

    item.append(checkbox, content, deleteButton);
    taskList.append(item);
  });
}

function toggleTask(taskId) {
  tasks = tasks.map((task) =>
    task.id === taskId ? { ...task, completed: !task.completed } : task
  );
  saveTasks();
  renderTasks();
}

function deleteTask(taskId) {
  tasks = tasks.filter((task) => task.id !== taskId);
  saveTasks();
  renderTasks();
}

function clearErrors() {
  titleError.textContent = '';
  dateError.textContent = '';
  formMessage.textContent = '';
  titleInput.removeAttribute('aria-invalid');
  dueDateInput.removeAttribute('aria-invalid');
}

form.addEventListener('submit', (event) => {
  event.preventDefault();
  clearErrors();

  const title = titleInput.value.trim();
  const dueDate = dueDateInput.value;
  let isValid = true;

  if (!title) {
    titleError.textContent = 'Введіть назву завдання.';
    titleInput.setAttribute('aria-invalid', 'true');
    isValid = false;
  } else if (title.length > 120) {
    titleError.textContent = 'Назва має містити не більше 120 символів.';
    titleInput.setAttribute('aria-invalid', 'true');
    isValid = false;
  }

  if (!dueDate) {
    dateError.textContent = 'Оберіть термін виконання.';
    dueDateInput.setAttribute('aria-invalid', 'true');
    isValid = false;
  } else if (dueDate < localToday) {
    dateError.textContent = 'Термін не може бути в минулому.';
    dueDateInput.setAttribute('aria-invalid', 'true');
    isValid = false;
  }

  if (!isValid) {
    (titleInput.getAttribute('aria-invalid') ? titleInput : dueDateInput).focus();
    return;
  }

  tasks.unshift({
    id: `${Date.now()}-${Math.random().toString(36).slice(2, 9)}`,
    title,
    priority: priorityInput.value,
    dueDate,
    completed: false,
  });

  saveTasks();
  activeFilter = 'all';
  updateFilterButtons();
  renderTasks();
  form.reset();
  dueDateInput.min = localToday;
  titleInput.focus();
});

function updateFilterButtons() {
  filterButtons.forEach((button) => {
    const isActive = button.dataset.filter === activeFilter;
    button.classList.toggle('is-active', isActive);
    button.setAttribute('aria-pressed', String(isActive));
  });
}

filterButtons.forEach((button) => {
  button.addEventListener('click', () => {
    activeFilter = button.dataset.filter;
    updateFilterButtons();
    renderTasks();
  });
});

renderTasks();
