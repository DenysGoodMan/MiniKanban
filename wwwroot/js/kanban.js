(() => {
    const storageKeys = {
        theme: 'mini-kanban-theme',
        notifications: 'mini-kanban-system-notifications'
    };

    function applyTheme(theme) {
        const normalized = theme === 'dark' ? 'dark' : 'light';
        document.documentElement.dataset.theme = normalized;
        const toggle = document.getElementById('themeToggle');
        const icon = toggle?.querySelector('.theme-icon');
        if (icon) {
            icon.textContent = normalized === 'dark' ? '☀️' : '🌙';
        }
    }

    const savedTheme = localStorage.getItem(storageKeys.theme);
    const preferredDark = window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches;
    applyTheme(savedTheme || (preferredDark ? 'dark' : 'light'));

    document.getElementById('themeToggle')?.addEventListener('click', () => {
        const nextTheme = document.documentElement.dataset.theme === 'dark' ? 'light' : 'dark';
        localStorage.setItem(storageKeys.theme, nextTheme);
        applyTheme(nextTheme);
        notify('Тему змінено', nextTheme === 'dark' ? 'Увімкнено темну тему.' : 'Увімкнено світлу тему.', 'success', false);
    });

    function notificationsAllowed() {
        return localStorage.getItem(storageKeys.notifications) === 'enabled' && 'Notification' in window && Notification.permission === 'granted';
    }

    function showSystemNotification(title, message) {
        if (!notificationsAllowed()) {
            return;
        }

        try {
            new Notification(title, {
                body: message,
                tag: 'mini-kanban',
                icon: '/favicon.ico'
            });
        } catch {
            // Browser notifications are optional. The in-app toast remains available.
        }
    }

    function notify(title, message, type = 'success', native = true) {
        const container = document.getElementById('toastContainer');
        if (!container) {
            return;
        }

        const toast = document.createElement('div');
        toast.className = `toast ${type}`;
        toast.setAttribute('role', 'status');

        const icon = document.createElement('span');
        icon.setAttribute('aria-hidden', 'true');
        icon.textContent = type === 'error' ? '⚠️' : '✅';

        const content = document.createElement('span');
        const titleNode = document.createElement('span');
        titleNode.className = 'toast-title';
        titleNode.textContent = title;
        const messageNode = document.createElement('span');
        messageNode.className = 'toast-message';
        messageNode.textContent = message;
        content.append(titleNode, messageNode);

        const close = document.createElement('button');
        close.className = 'toast-close';
        close.type = 'button';
        close.setAttribute('aria-label', 'Закрити');
        close.textContent = '×';
        close.addEventListener('click', () => toast.remove());

        toast.append(icon, content, close);
        container.appendChild(toast);
        window.setTimeout(() => toast.remove(), 4200);

        if (native) {
            showSystemNotification(title, message);
        }
    }

    window.MiniKanbanNotify = notify;

    const notificationToggle = document.getElementById('notificationToggle');
    notificationToggle?.addEventListener('click', async () => {
        if (!('Notification' in window)) {
            notify('Сповіщення недоступні', 'Ваш браузер не підтримує системні сповіщення.', 'error', false);
            return;
        }

        if (Notification.permission === 'granted') {
            localStorage.setItem(storageKeys.notifications, 'enabled');
            notify('Системні сповіщення увімкнено', 'Тепер важливі дії будуть дублюватися у сповіщення браузера.', 'success', true);
            return;
        }

        if (Notification.permission === 'denied') {
            notify('Сповіщення заблоковано', 'Дозвіл потрібно змінити в налаштуваннях сайту у браузері.', 'error', false);
            return;
        }

        const permission = await Notification.requestPermission();
        if (permission === 'granted') {
            localStorage.setItem(storageKeys.notifications, 'enabled');
            notify('Системні сповіщення увімкнено', 'MiniKanban зможе показувати системні повідомлення.', 'success', true);
        } else {
            localStorage.setItem(storageKeys.notifications, 'disabled');
            notify('Сповіщення не увімкнено', 'Без дозволу браузера працюватимуть тільки повідомлення всередині сторінки.', 'error', false);
        }
    });

    document.querySelectorAll('.app-notification[data-toast-message]').forEach(notification => {
        const message = notification.dataset.toastMessage;
        const type = notification.dataset.toastType || 'success';
        if (message) {
            notify(type === 'error' ? 'Помилка' : 'Готово', message, type);
        }
    });

    const cards = document.querySelectorAll('.task-card[draggable="true"]');
    const columns = document.querySelectorAll('.kanban-column[data-status]');

    if (!cards.length || !columns.length) {
        return;
    }

    cards.forEach(card => {
        card.addEventListener('dragstart', event => {
            event.dataTransfer.setData('text/plain', card.dataset.taskId);
            event.dataTransfer.effectAllowed = 'move';
            card.classList.add('dragging');
        });

        card.addEventListener('dragend', () => {
            card.classList.remove('dragging');
            columns.forEach(column => column.classList.remove('drag-over'));
        });
    });

    columns.forEach(column => {
        column.addEventListener('dragover', event => {
            event.preventDefault();
            event.dataTransfer.dropEffect = 'move';
            column.classList.add('drag-over');
        });

        column.addEventListener('dragleave', event => {
            if (!column.contains(event.relatedTarget)) {
                column.classList.remove('drag-over');
            }
        });

        column.addEventListener('drop', async event => {
            event.preventDefault();
            column.classList.remove('drag-over');

            const taskId = event.dataTransfer.getData('text/plain');
            const status = column.dataset.status;
            const card = document.querySelector(`.task-card[data-task-id="${taskId}"]`);
            const dropZone = column.querySelector('.drop-zone');

            if (!taskId || !status || !card || !dropZone) {
                return;
            }

            try {
                const response = await fetch('/Tasks/UpdateStatus', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ taskId: Number(taskId), status })
                });

                if (!response.ok) {
                    throw new Error('Status update failed');
                }

                const result = await response.json();
                dropZone.prepend(card);
                notify('Статус оновлено', result.message || 'Завдання переміщено між колонками.', 'success');
                setTimeout(() => window.location.reload(), 620);
            } catch (error) {
                notify('Помилка', 'Не вдалося змінити статус. Спробуйте ще раз.', 'error');
                console.error(error);
            }
        });
    });
})();
