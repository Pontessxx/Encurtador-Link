// Menu: para criar uma página, adicione o arquivo aqui. A ordem vale para "anterior e próxima"
const NAV = [
  ['Começar', [
    ['index.html', 'Introdução'],
    ['rodar.html', 'Rodando o projeto'],
    ['env.html', 'Arquivo .env'],
  ]],
  ['API', [
    ['encurtar.html', 'Encurtar', 'POST'],
    ['redirecionar.html', 'Redirecionar', 'GET'],
  ]],
  ['System design', [
    ['requisitos.html', 'Requisitos e estimativas'],
    ['arquitetura.html', 'Arquitetura'],
    ['codigo-curto.html', 'Código curto e ID'],
    ['banco.html', 'Banco de dados'],
    ['cassandra-postgres.html', 'Cassandra ou PostgreSQL'],
  ]],
  ['Projeto', [
    ['custos.html', 'Custos'],
    ['decisoes.html', 'Decisões'],
    ['proximos.html', 'Próximos passos'],
  ]],
];

const pages = NAV.flatMap(([group, items]) => items.map(([href, title]) => ({ group, href, title })));
const currentFile = location.pathname.split('/').pop() || 'index.html';
const currentIndex = pages.findIndex(p => p.href === currentFile);
const main = document.querySelector('main');
const section = main.querySelector('section');

// Topo e menu, iguais em todas as páginas
const verb = method => method ? `<b class="verb ${method.toLowerCase()}">${method}</b>` : '';
const menu = NAV.map(([group, items]) => `
  <div class="group">
    <h4>${group}</h4>
    ${items.map(([href, title, method]) => `
      <a href="${href}"${href === currentFile ? ' class="active" aria-current="page"' : ''}><span>${title}</span>${verb(method)}</a>`).join('')}
  </div>`).join('');

document.body.insertAdjacentHTML('afterbegin', `
  <header class="topbar">
    <button id="menu" class="btn menu" aria-label="Abrir menu">☰</button>
    <a class="brand" href="index.html"><i>/e</i> Encurtador <span>docs</span></a>
    <input id="search" type="search" placeholder="Buscar no menu  ( / )" aria-label="Buscar no menu">
    <button id="theme" class="btn">Tema</button>
  </header>
  <nav class="sidebar" id="sidebar">${menu}</nav>`);

// Nome do grupo acima do título
const heading = section.querySelector('h1, h2');
if (currentIndex > 0) {
  heading.insertAdjacentHTML('beforebegin', `<p class="eyebrow">${pages[currentIndex].group}</p>`);
}

// Tabelas ganham borda e rolam na horizontal quando não cabem
document.querySelectorAll('main table').forEach(table => {
  const wrap = document.createElement('div');
  wrap.className = 'table-wrap';
  table.before(wrap);
  wrap.appendChild(table);
});

// Abas de código (ignora blocos com a classe "static")
document.querySelectorAll('.code').forEach(panel => {
  const buttons = panel.querySelectorAll('.tabs button');
  const blocks = panel.querySelectorAll('pre:not(.static)');
  const show = index => {
    buttons.forEach((b, i) => b.classList.toggle('active', i === index));
    blocks.forEach((p, i) => p.hidden = i !== index);
  };
  buttons.forEach((b, i) => b.addEventListener('click', () => show(i)));
  show(0);
});

// Botão de copiar
document.querySelectorAll('.code pre').forEach(pre => {
  const button = document.createElement('button');
  button.className = 'copy';
  button.textContent = 'Copiar';
  button.addEventListener('click', async () => {
    try {
      await navigator.clipboard.writeText(pre.querySelector('code').textContent);
      button.textContent = 'Copiado';
    } catch {
      button.textContent = 'Falhou';
    }
    setTimeout(() => button.textContent = 'Copiar', 1500);
  });
  pre.appendChild(button);
});

// Tema claro/escuro (o tema inicial é definido em theme.js)
const root = document.documentElement;
document.getElementById('theme').addEventListener('click', () => {
  root.dataset.theme = root.dataset.theme === 'dark' ? 'light' : 'dark';
  localStorage.setItem('theme', root.dataset.theme);
});

// Menu no celular e filtro
const sidebar = document.getElementById('sidebar');
const search = document.getElementById('search');
document.getElementById('menu').addEventListener('click', () => sidebar.classList.toggle('open'));

search.addEventListener('input', () => {
  const term = search.value.trim().toLowerCase();
  sidebar.querySelectorAll('.group').forEach(group => {
    const links = [...group.querySelectorAll('a')];
    links.forEach(a => a.hidden = !a.textContent.toLowerCase().includes(term));
    group.hidden = links.every(a => a.hidden);
  });
  if (term) sidebar.classList.add('open');
});
// Enter abre o primeiro resultado
search.addEventListener('keydown', e => {
  if (e.key === 'Enter' && search.value.trim()) sidebar.querySelector('a:not([hidden])')?.click();
});
document.addEventListener('keydown', e => {
  if (e.key === '/' && !e.target.matches('input, textarea')) {
    e.preventDefault();
    search.focus();
  }
});

// Mantém a página atual visível no menu
sidebar.querySelector('a.active')?.scrollIntoView({ block: 'nearest' });

// Índice "Nesta página", só em páginas longas sem painel lateral
const subtitles = [...section.querySelectorAll('h3')];
if (!section.classList.contains('split') && subtitles.length >= 3) {
  const toc = document.createElement('aside');
  toc.className = 'toc';
  toc.innerHTML = '<h4>Nesta página</h4>';
  const links = subtitles.map((title, i) => {
    title.id ||= 't-' + (title.textContent.normalize('NFD').replace(/[̀-ͯ]/g, '')
      .toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/^-|-$/g, '') || i);
    const a = document.createElement('a');
    a.href = '#' + title.id;
    a.textContent = title.textContent;
    toc.appendChild(a);
    return a;
  });
  section.appendChild(toc);
  section.classList.add('with-toc');

  // Destaca o último subtítulo que já passou pelo topo
  const highlight = () => {
    const atEnd = innerHeight + scrollY >= document.body.scrollHeight - 2;
    const passed = subtitles.filter(t => t.getBoundingClientRect().top < 140).length;
    const active = atEnd ? links.length - 1 : Math.max(0, passed - 1);
    links.forEach((a, i) => a.classList.toggle('active', i === active));
  };
  addEventListener('scroll', highlight, { passive: true });
  highlight();
  // Reposiciona quando a página é aberta direto em um subtítulo
  if (location.hash) document.getElementById(location.hash.slice(1))?.scrollIntoView();
}

// Navegação anterior e próxima, na ordem do menu
if (currentIndex >= 0) {
  const pager = document.createElement('div');
  pager.className = 'pager';
  [[pages[currentIndex - 1], 'prev', '← Anterior'], [pages[currentIndex + 1], 'next', 'Próxima →']]
    .forEach(([target, side, caption]) => {
      if (!target) return;
      pager.insertAdjacentHTML('beforeend',
        `<a class="${side}" href="${target.href}"><small>${caption}</small>${target.title}</a>`);
    });
  main.appendChild(pager);
}

// Calculadora de estimativas
const calc = document.getElementById('calc');
if (calc) {
  // Abaixo de 1, usa algarismos significativos para o valor não virar "0"
  const format = n => n.toLocaleString('pt-BR',
    n > 0 && n < 1 ? { maximumSignificantDigits: 2 } : { maximumFractionDigits: 2 });
  const formatBytes = n => {
    const units = ['B', 'KB', 'MB', 'GB', 'TB', 'PB'];
    let i = 0;
    while (n >= 1000 && i < units.length - 1) { n /= 1000; i++; }
    return `${format(n)} ${units[i]}`;
  };
  const estimate = () => {
    const value = name => Math.max(0, Number(calc.elements[name].value) || 0);
    const perDay = Number(calc.elements.urls.value.replace(/\D/g, '')); // o campo tem pontos de milhar
    const writes = perDay / 86400;
    const records = perDay * 365 * value('years');
    let length = 1;
    while (62 ** length < records) length++;
    calc.elements.writes.value = format(writes);
    calc.elements.reads.value = format(writes * value('ratio'));
    calc.elements.records.value = format(records);
    calc.elements.storage.value = formatBytes(records * value('bytes'));
    calc.elements.minlen.value = `${length} ${length === 1 ? 'caractere' : 'caracteres'}`;

    // Sugestão de banco: regra de partida, não é um limite oficial dos bancos
    const reads = writes * value('ratio');
    const size = records * value('bytes');
    let db, why;
    if (writes > 1000 || size > 1e12) {
      db = 'Avalie Cassandra';
      why = 'Mais de 1.000 gravações/s ou mais de 1 TB de dados. Compare com PostgreSQL em um teste de carga.';
    } else if (perDay <= 100000 && reads <= 10000) {
      db = 'PostgreSQL';
      why = 'Volume pequeno: é mais simples e barato de operar que um cluster Cassandra.';
    } else {
      db = 'PostgreSQL, com teste de carga';
      why = 'Comece por ele e confirme o tempo de resposta. Se as leituras pesarem, avalie cache ou réplicas.';
    }
    calc.elements.db.value = db;
    calc.elements.why.value = why;
  };
  // Coloca os pontos de milhar enquanto digita (100.000.000), sem tirar o cursor do lugar
  calc.elements.urls.addEventListener('input', e => {
    const input = e.target;
    const digitsBeforeCursor = input.value.slice(0, input.selectionStart).replace(/\D/g, '').length;
    input.value = input.value.replace(/\D/g, '').replace(/\B(?=(\d{3})+$)/g, '.');
    let cursor = 0;
    for (let digits = 0; cursor < input.value.length && digits < digitsBeforeCursor; cursor++) {
      if (input.value[cursor] !== '.') digits++;
    }
    input.setSelectionRange(cursor, cursor);
  });
  calc.addEventListener('input', estimate);
  calc.addEventListener('submit', e => e.preventDefault());
  estimate();
}
