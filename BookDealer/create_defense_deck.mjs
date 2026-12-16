import { PresentationFile, FileBlob } from 'file:///C:/Program%20Files/WindowsApps/OpenAI.CodexPrimaryRuntime.v26-1130-87-0_26.1130.87.0_x64__3k8sg7r9htsxt/dependencies/node/node_modules/@oai/artifact-tool/dist/artifact_tool.mjs';

const source = 'E:/User/PrezaFin_shablon-arial_itog.pptx';
const output = 'C:/Users/hasul/source/repos/BookDealer/BookDealer/ВКР_Хачатрян_книжный_магазин_по_примеру.pptx';
const p = await PresentationFile.importPptx(await FileBlob.load(source));

// Reuse the clean white content layout for the ten body slides.
const blankLayout = p.slides.items[3];
for (let i = 0; i < 9; i++) blankLayout.duplicate();
for (let i = p.slides.items.length - 1; i >= 13; i--) p.slides.delete(i);
p.slides.delete(2); // remove the template's unrelated building photo slide

function addText(slide, text, x, y, w, h, style = {}) {
  const shape = slide.shapes.add({ geometry: 'textbox', position: { left: x, top: y, width: w, height: h }, fill: 'none', line: { style: 'solid', fill: 'none', width: 0 } });
  shape.text = text;
  shape.text.style = { fontFace: 'Arial', fontSize: '18pt', color: '#173C42', verticalAlignment: 'top', ...style };
  return shape;
}
function addPanel(slide, x, y, w, h, label, opts = {}) {
  const box = slide.shapes.add({ geometry: 'roundRect', position: { left: x, top: y, width: w, height: h }, fill: opts.fill || '#F2F7F8', line: { style: 'solid', fill: opts.line || '#C9DDE1', width: 1.2 } });
  const bar = slide.shapes.add({ geometry: 'rect', position: { left: x, top: y, width: 9, height: h }, fill: opts.accent || '#007C89', line: { style: 'solid', fill: 'none', width: 0 } });
  addText(slide, label, x + 24, y + 18, w - 42, h - 30, { fontSize: opts.fontSize || '17pt', color: opts.color || '#24383A', bold: !!opts.bold });
  return [box, bar];
}
function addPlaceholder(slide, x, y, w, h, label) {
  slide.shapes.add({ geometry: 'roundRect', position: { left: x, top: y, width: w, height: h }, fill: '#F7F9FA', line: { style: 'solid', fill: '#8BAEB4', width: 1.4 } });
  addText(slide, label, x + 24, y + 20, w - 48, h - 40, { fontSize: '18pt', color: '#55777D', alignment: 'center', verticalAlignment: 'middle', bold: true });
}
function clearText(slide) { for (const shape of slide.shapes.items) if (shape.text && String(shape.text).trim()) shape.text = ''; }

// Cover and contents keep the supplied university template.
clearText(p.slides.items[0]);
const cover = p.slides.items[0];
addText(cover, 'КОЛЛЕДЖ ИНФОРМАТИКИ И ПРОГРАММИРОВАНИЯ', 75, 110, 1080, 40, { fontSize: '17pt', color: '#FFFFFF', alignment: 'center' });
addText(cover, 'Курсовая работа на тему:\n«Проектирование и разработка базы данных\nдля книжного магазина»', 85, 235, 1090, 175, { fontSize: '30pt', color: '#FFFFFF', bold: true, alignment: 'left' });
addText(cover, 'Выполнила: Хачатрян Асмик Гегамовна\nГруппа: 4ИСИП-323\nРуководитель: Ковалевский М.В.', 735, 490, 465, 105, { fontSize: '16pt', color: '#FFFFFF', alignment: 'right' });
addText(cover, '16.12.2026', 75, 645, 260, 34, { fontSize: '16pt', color: '#FFFFFF' });

const agenda = p.slides.items[1]; clearText(agenda);
for (const shape of [...agenda.shapes.items]) if (shape.position?.height === 0) shape.delete();
addText(agenda, 'Содержание презентации', 70, 50, 900, 65, { fontSize: '30pt', color: '#FFFFFF', bold: true });
addText(agenda, 'Введение     3–6', 80, 160, 500, 48, { fontSize: '20pt', color: '#FFFFFF' });
addText(agenda, 'Актуальность проекта                         3\nЦель работы                                        4\nОбъект и предмет                               5\nЗадачи работы                                     6', 80, 225, 520, 285, { fontSize: '17pt', color: '#FFFFFF' });
addText(agenda, 'Разработка     7–11', 675, 160, 530, 48, { fontSize: '20pt', color: '#FFFFFF' });
addText(agenda, 'Инструментальные средства                 7\nПроектирование базы данных                  8\nФункциональная схема                           9\nГлавная страница                                10\nФункции приложения                           11', 675, 225, 530, 330, { fontSize: '17pt', color: '#FFFFFF' });
addText(agenda, 'Проверка сценариев                                                     12', 80, 580, 1120, 50, { fontSize: '20pt', color: '#FFFFFF' });

// Content follows the 12-slide sequence shown in the report appendix.
for (let i = 2; i < 12; i++) clearText(p.slides.items[i]);

// 3. Relevance
{
 const s=p.slides.items[2]; addText(s,'Актуальность проекта',70,50,680,68,{fontSize:'31pt',bold:true,color:'#173C42'});
 addPanel(s,75,155,650,220,'Проблемы процесса\n• Каталог, остатки, корзина и заказы требуют согласованного хранения.\n• При раздельном учёте сложнее обновлять сведения о книгах.\n• Покупателю нужно быстро находить книгу и видеть её описание.');
 addPanel(s,75,405,650,210,'Зачем нужна система\nЕдиная база данных связывает каталог с пользователями, заказами и отзывами. Приложение даёт покупателю и администратору доступ к нужным операциям.');
 addPlaceholder(s,790,165,405,430,'МЕСТО ДЛЯ СКРИНШОТА\nкаталога книг');
}
// 4. Goal
{
 const s=p.slides.items[3]; addText(s,'Цель работы',55,45,800,55,{fontSize:'29pt',bold:true,color:'#173C42'});
 addPanel(s,65,135,1150,180,'Цель проекта\nСпроектировать и реализовать базу данных книжного магазина и настольное приложение для работы с каталогом и заказами.',{fontSize:'19pt'});
 addPanel(s,65,355,550,205,'Результат\nСвязанная база данных и приложение для покупателя и администратора.',{fontSize:'17pt',accent:'#244A7C'});
 addPanel(s,665,355,550,205,'Практическая значимость\nКаталог, корзина, оформление заказов и управление магазином доступны в одной системе.',{fontSize:'17pt',accent:'#368D72'});
}
// 5. Object and subject
{
 const s=p.slides.items[4]; addText(s,'Объект и предмет исследования',55,50,1030,60,{fontSize:'27pt',bold:true,color:'#173C42'});
 addPanel(s,75,185,525,370,'Объект исследования\n\nПроцессы работы книжного магазина: ведение каталога, подбор товаров и оформление заказов.',{fontSize:'19pt'});
 addPanel(s,665,185,525,370,'Предмет исследования\n\nСтруктура базы данных и программные средства хранения и обработки сведений о книгах, пользователях, корзине, заказах и отзывах.',{fontSize:'19pt',accent:'#244A7C'});
}
// 6. Tasks
{
 const s=p.slides.items[5]; addText(s,'Задачи работы',55,50,900,60,{fontSize:'29pt',bold:true,color:'#173C42'});
 const cards=[
  '01\nАнализ предметной области и требований',
  '02\nОпределение сущностей и связей базы данных',
  '03\nСоздание схемы БД и тестовых данных',
  '04\nРазработка приложения на WPF',
  '05\nРеализация функций покупателя и администратора',
  '06\nПроверка основных пользовательских сценариев'
 ];
 const xs=[65,455,845], ys=[145,360]; cards.forEach((v,j)=>addPanel(s,xs[j%3],ys[Math.floor(j/3)],345,165,v,{fontSize:'16pt',bold:true,accent:j%2?'#244A7C':'#007C89'}));
}
// 7. Tools
{
 const s=p.slides.items[6]; addText(s,'Инструментальные средства разработки',55,45,1120,60,{fontSize:'28pt',bold:true,color:'#173C42'});
 const tools=[['C#','Язык программирования'],['WPF и XAML','Пользовательский интерфейс'],['.NET Framework','Платформа приложения'],['Entity Framework','Доступ к данным, подход Database First'],['Microsoft SQL Server','Система управления базами данных'],['Visual Studio','Среда разработки']];
 const xs=[65,660], ys=[135,290,445]; tools.forEach((v,j)=>addPanel(s,xs[j%2],ys[Math.floor(j/2)],545,125,`${v[0]}\n${v[1]}`,{fontSize:'16pt',bold:true,accent:j%2?'#244A7C':'#007C89'}));
 // Cover a stray template glyph over its teal footer.
}
// 8. Database design
{
 const s=p.slides.items[7]; addText(s,'Проектирование базы данных',55,45,850,55,{fontSize:'28pt',bold:true,color:'#173C42'});
 addText(s,'ER-модель: основные сущности и связи',70,115,600,40,{fontSize:'17pt',bold:true,color:'#173C42'});
 addPlaceholder(s,65,165,735,395,'МЕСТО ДЛЯ ER-ДИАГРАММЫ\nсущностей книжного магазина');
 addPanel(s,850,145,355,125,'Каталог\nКниги, жанры и авторы');
 addPanel(s,850,290,355,125,'Пользователи\nУчётные записи и роли',{accent:'#244A7C'});
 addPanel(s,850,435,355,125,'Покупки\nКорзина, заказы, адреса и отзывы',{fontSize:'15pt'});
}
// 9. Functional scheme
{
 const s=p.slides.items[8]; addText(s,'Функциональная схема программы',55,45,1000,60,{fontSize:'28pt',bold:true,color:'#173C42'});
 addText(s,'Покупатель и администратор работают с общей базой данных',70,110,880,38,{fontSize:'16pt',bold:true,color:'#173C42'});
 addPlaceholder(s,65,165,700,390,'МЕСТО ДЛЯ СХЕМЫ\nфункции и потоки данных');
 addPanel(s,805,160,390,110,'Покупатель\nКаталог, избранное, корзина и заказ');
 addPanel(s,805,295,390,110,'Профиль\nЛичные данные, история заказов и отзывы',{accent:'#244A7C'});
 addPanel(s,805,430,390,110,'Администратор\nКниги, пользователи и заказы');
}
// 10. Main application screen
{
 const s=p.slides.items[9]; addText(s,'Главная страница программы',55,45,1000,60,{fontSize:'28pt',bold:true,color:'#173C42'});
 addPlaceholder(s,115,135,1050,455,'МЕСТО ДЛЯ СКРИНШОТА\nглавного каталога книжного магазина');
 addText(s,'Каталог книг с поиском, карточками товаров и переходом к основным разделам',140,605,1000,38,{fontSize:'15pt',color:'#173C42',alignment:'center'});
}
// 11. App functionality/admin
{
 const s=p.slides.items[10]; addText(s,'Функции приложения',55,45,950,60,{fontSize:'29pt',bold:true,color:'#173C42'});
 addPlaceholder(s,65,150,700,390,'МЕСТО ДЛЯ СКРИНШОТА\nкорзины, заказа или админ-панели');
 addPanel(s,805,145,390,112,'Покупка\nКоличество товаров и итоговая цена');
 addPanel(s,805,280,390,112,'Оформление\nСпособ оплаты и адрес доставки',{accent:'#244A7C'});
 addPanel(s,805,415,390,112,'Управление\nКниги, пользователи и статусы заказов');
}
// 12. Testing and development
{
 const s=p.slides.items[11]; addText(s,'Проверка и дальнейшее развитие',55,45,1100,60,{fontSize:'28pt',bold:true,color:'#173C42'});
 addPanel(s,65,145,540,245,'Основные сценарии проверки\nАвторизация и регистрация\nПоиск книги и просмотр карточки\nИзменение корзины и оформление заказа\nРабота с отзывами и функциями администратора',{fontSize:'16pt',accent:'#368D72'});
 addPanel(s,665,145,550,245,'Что можно улучшить\nИнтеграция платёжного сервиса\nУведомления о статусе доставки\nРезервное копирование данных\nРасширение отчётности',{fontSize:'16pt'});
 addText(s,'МЕСТО ДЛЯ ИЗОБРАЖЕНИЯ: скриншот проверки или схема сценария',95,465,1080,50,{fontSize:'16pt',color:'#55777D',alignment:'center'});
}

for (let i=p.slides.items.length-1;i>=12;i--) p.slides.delete(i);
const pptx=await PresentationFile.exportPptx(p); await pptx.save(output);
console.log(`Created ${output}; slides=${p.slides.items.length}`);
