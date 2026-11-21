const form = document.querySelector('#search-form');
const input = document.querySelector('#query');
const error = document.querySelector('#error');
const profile = document.querySelector('#profile');
const profileFields = document.querySelector('#profile-fields');
const academic = document.querySelector('#academic');
const summary = document.querySelector('#summary');
const semesters = document.querySelector('#semesters');
const rewards = document.querySelector('#rewards');
const disciplines = document.querySelector('#disciplines');

function field(label, value) {
  const item = document.createElement('div');
  item.className = 'field-value';
  const caption = document.createElement('span');
  caption.textContent = label;
  const content = document.createElement('strong');
  content.textContent = value ?? '—';
  item.append(caption, content);
  return item;
}

function renderList(target, values, titleKey) {
  target.replaceChildren();
  if (!values?.length) {
    const empty = document.createElement('p');
    empty.className = 'empty';
    empty.textContent = 'Không có dữ liệu.';
    target.append(empty);
    return;
  }
  values.forEach(value => {
    const item = document.createElement('div');
    item.className = 'list-item';
    const strong = document.createElement('strong');
    strong.textContent = value[titleKey];
    const description = document.createElement('div');
    description.className = 'muted';
    description.textContent = `${value.semesterCode} · ${value.issuedDate} · ${value.description}`;
    item.append(strong, description);
    target.append(item);
  });
}

function renderAcademic(record) {
  const details = record.academicSummary;
  summary.replaceChildren(
    field('GPA tích lũy', details.currentGpa),
    field('Trung bình hệ 10', details.cumulativeAverage10),
    field('Tín chỉ đã học', details.attemptedCredits),
    field('Tín chỉ đạt', details.earnedCredits),
    field('Học kỳ hoàn thành', details.completedSemesters)
  );
  semesters.replaceChildren();
  record.semesters.forEach(semester => {
    const section = document.createElement('section');
    section.className = 'semester';
    const heading = document.createElement('h3');
    heading.textContent = `${semester.semesterName} · GPA ${semester.semesterGpa} · TB ${semester.averageScore10}`;
    const wrap = document.createElement('div');
    wrap.className = 'table-wrap';
    const table = document.createElement('table');
    const head = document.createElement('thead');
    const headerRow = document.createElement('tr');
    ['Mã môn', 'Tên môn', 'Tín chỉ', 'Điểm 10', 'Điểm 4', 'Kết quả'].forEach(label => {
      const cell = document.createElement('th');
      cell.textContent = label;
      headerRow.append(cell);
    });
    head.append(headerRow);
    const body = document.createElement('tbody');
    semester.grades.forEach(grade => {
      const row = document.createElement('tr');
      [grade.subjectCode, grade.subjectName, grade.credits, grade.finalScore10, grade.gradePoint4, grade.result]
        .forEach(value => { const cell = document.createElement('td'); cell.textContent = value; row.append(cell); });
      body.append(row);
    });
    table.append(head, body);
    wrap.append(table);
    section.append(heading, wrap);
    semesters.append(section);
  });
  renderList(rewards, record.rewards, 'title');
  renderList(disciplines, record.disciplines, 'title');
  academic.classList.remove('hidden');
}

async function search(query) {
  error.classList.add('hidden');
  profile.classList.add('hidden');
  academic.classList.add('hidden');
  const response = await fetch(`/api/fap/search?query=${encodeURIComponent(query)}`);
  const person = await response.json().catch(() => ({}));
  if (!response.ok) throw new Error(person.detail || person.title || 'Không tìm thấy hồ sơ FAP.');

  profileFields.replaceChildren(
    field('FEID ID liên kết', person.feidId),
    field('Họ tên', person.fullName),
    field('Loại hồ sơ', person.personType),
    field('Email', person.email),
    field('Roll Number', person.rollNumber),
    field('Mã cán bộ', person.staffCode),
    field('Campus', person.campus),
    field('Trạng thái', person.status),
    field('Ngành', person.major),
    field('Phòng ban', person.department),
    field('Chức vụ', person.position),
    field('Học kỳ hiện tại', person.currentSemester)
  );
  profile.classList.remove('hidden');

  if (person.personType === 'Student' && person.rollNumber) {
    const academicResponse = await fetch(`/api/fap/students/${encodeURIComponent(person.rollNumber)}/academic-record`);
    if (academicResponse.ok) renderAcademic(await academicResponse.json());
  }
}

form.addEventListener('submit', event => {
  event.preventDefault();
  search(input.value.trim()).catch(reason => {
    error.textContent = reason.message;
    error.classList.remove('hidden');
  });
});

document.querySelectorAll('.example').forEach(button => button.addEventListener('click', () => {
  input.value = button.dataset.query;
  form.requestSubmit();
}));

