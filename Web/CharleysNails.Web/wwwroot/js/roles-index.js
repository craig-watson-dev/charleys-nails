(function () {
    var sections = document.getElementById('roleAdminSections');
    var sectionButtons = document.querySelectorAll('.roleSectionToggle');
    var roleInlinePanelSlot = document.getElementById('roleInlinePanelSlot');
    var editPanel = document.getElementById('roleInlineEditPanel');
    var editIdInput = document.getElementById('roleInlineEditId');
    var editNameInput = document.getElementById('roleInlineEditName');
    var editCancelButton = document.getElementById('roleInlineEditCancel');
    var editButtons = document.querySelectorAll('.roleEditTrigger');
    var deletePanel = document.getElementById('roleInlineDeletePanel');
    var deleteIdInput = document.getElementById('roleInlineDeleteId');
    var deleteName = document.getElementById('roleInlineDeleteName');
    var deleteCancelButton = document.getElementById('roleInlineDeleteCancel');
    var deleteButtons = document.querySelectorAll('.roleDeleteTrigger');
    var filter = document.querySelector('.roleUsersSearchFilter');
    var manageButtons = document.querySelectorAll('.roleUsersManageButton');
    var managePanels = document.querySelectorAll('.roleUsersManagePanel');
    var closeButtons = document.querySelectorAll('.roleUsersManageClose');
    var scrollAnimationFrame = null;

    function clearEditPanel() {
        if (editIdInput) {
            editIdInput.value = '';
        }

        if (editNameInput) {
            editNameInput.value = '';
        }
    }

    function clearDeletePanel() {
        if (deleteIdInput) {
            deleteIdInput.value = '';
        }

        if (deleteName) {
            deleteName.textContent = '';
        }
    }

    function resetRolePanelMotion(panel) {
        if (!panel) {
            return;
        }

        panel.classList.remove('is-slide-left', 'is-slide-right');
    }

    function isRolePanelOpen(panel) {
        return panel && panel.classList.contains('is-open');
    }

    function closeRolePanel(panel, direction, clearPanel, onClosed) {
        if (!panel) {
            if (onClosed) {
                onClosed();
            }

            return;
        }

        if (panel.rolePanelCloseTimer) {
            window.clearTimeout(panel.rolePanelCloseTimer);
            panel.rolePanelCloseTimer = null;
        }

        resetRolePanelMotion(panel);

        if (!isRolePanelOpen(panel)) {
            if (clearPanel) {
                clearPanel();
            }

            if (onClosed) {
                onClosed();
            }

            return;
        }

        if (direction) {
            panel.classList.add(direction === 'left' ? 'is-slide-left' : 'is-slide-right');
        }

        window.requestAnimationFrame(function () {
            panel.classList.remove('is-open');
            panel.setAttribute('aria-hidden', 'true');
        });

        panel.rolePanelCloseTimer = window.setTimeout(function () {
            resetRolePanelMotion(panel);

            if (clearPanel) {
                clearPanel();
            }

            panel.rolePanelCloseTimer = null;

            if (onClosed) {
                onClosed();
            }
        }, 280);
    }

    function updateRolePanelSlot() {
        if (!roleInlinePanelSlot) {
            return;
        }

        if (isRolePanelOpen(editPanel) || isRolePanelOpen(deletePanel)) {
            roleInlinePanelSlot.classList.add('is-open');
            return;
        }

        roleInlinePanelSlot.classList.remove('is-open');
    }

    function closeEditPanel(options) {
        options = options || {};
        closeRolePanel(editPanel, options.direction, clearEditPanel, options.onClosed);
    }

    function closeDeletePanel(options) {
        options = options || {};
        closeRolePanel(deletePanel, options.direction, clearDeletePanel, options.onClosed);
    }

    function closeRolePanels(scrollToTop, direction, onClosed) {
        var openPanels = [];

        if (isRolePanelOpen(editPanel)) {
            openPanels.push({
                panel: editPanel,
                clearPanel: clearEditPanel
            });
        }

        if (isRolePanelOpen(deletePanel)) {
            openPanels.push({
                panel: deletePanel,
                clearPanel: clearDeletePanel
            });
        }

        if (!openPanels.length) {
            if (onClosed) {
                onClosed();
            }

            return;
        }

        function collapseRolePanels() {
            var remainingPanels = openPanels.length;

            openPanels.forEach(function (item) {
                closeRolePanel(item.panel, direction, item.clearPanel, function () {
                    remainingPanels -= 1;

                    if (!remainingPanels) {
                        updateRolePanelSlot();

                        if (onClosed) {
                            onClosed();
                        }
                    }
                });
            });
        }

        if (scrollToTop) {
            animateScrollTo(0, 1200, collapseRolePanels);
            return;
        }

        collapseRolePanels();
    }

    function animateScrollTo(targetTop, duration, onComplete) {
        if (scrollAnimationFrame) {
            window.cancelAnimationFrame(scrollAnimationFrame);
        }

        var startTop = window.pageYOffset || document.documentElement.scrollTop;
        var maxTop = document.documentElement.scrollHeight - window.innerHeight;
        var safeTargetTop = Math.max(0, Math.min(targetTop, maxTop));
        var distance = safeTargetTop - startTop;
        var startTime = null;

        if (Math.abs(distance) < 1) {
            if (onComplete) {
                onComplete();
            }

            return;
        }

        function easeInOutCubic(progress) {
            return progress < 0.5
                ? 4 * progress * progress * progress
                : 1 - Math.pow(-2 * progress + 2, 3) / 2;
        }

        function step(timestamp) {
            if (!startTime) {
                startTime = timestamp;
            }

            var progress = Math.min((timestamp - startTime) / duration, 1);
            window.scrollTo(0, startTop + (distance * easeInOutCubic(progress)));

            if (progress < 1) {
                scrollAnimationFrame = window.requestAnimationFrame(step);
            } else {
                scrollAnimationFrame = null;
                if (onComplete) {
                    onComplete();
                }
            }
        }

        scrollAnimationFrame = window.requestAnimationFrame(step);
    }

    function closeManagePanels(scrollToTop, onClosed) {
        var hadOpenPanel = false;

        function collapsePanels() {
            managePanels.forEach(function (panel) {
                panel.classList.remove('is-open');
                panel.setAttribute('aria-hidden', 'true');
            });

            if (onClosed) {
                window.setTimeout(onClosed, 260);
            }
        }

        managePanels.forEach(function (panel) {
            if (panel.classList.contains('is-open')) {
                hadOpenPanel = true;
            }
        });

        if (scrollToTop && hadOpenPanel) {
            animateScrollTo(0, 950, collapsePanels);
            return;
        }

        collapsePanels();
    }

    function scrollManagePanelIntoView(panel) {
        window.setTimeout(function () {
            var bottomGap = 44;
            var rect = panel.getBoundingClientRect();
            var scrollTop = window.pageYOffset || document.documentElement.scrollTop;
            var targetTop = scrollTop + rect.bottom - window.innerHeight + bottomGap;

            if (targetTop > scrollTop) {
                animateScrollTo(targetTop, 1200);
            }
        }, 280);
    }

    function scrollRolePanelIntoView(panel) {
        window.setTimeout(function () {
            var bottomGap = 44;
            var rect = panel.getBoundingClientRect();
            var scrollTop = window.pageYOffset || document.documentElement.scrollTop;
            var targetTop = scrollTop + rect.bottom - window.innerHeight + bottomGap;

            if (targetTop > scrollTop) {
                animateScrollTo(targetTop, 1400);
            }
        }, 280);
    }

    function openRolePanel(panel, direction) {
        if (!panel) {
            return;
        }

        if (panel.rolePanelCloseTimer) {
            window.clearTimeout(panel.rolePanelCloseTimer);
            panel.rolePanelCloseTimer = null;
        }

        resetRolePanelMotion(panel);

        if (direction) {
            panel.classList.add(direction === 'left' ? 'is-slide-left' : 'is-slide-right');
        }

        panel.classList.add('is-open');
        panel.setAttribute('aria-hidden', 'false');
        updateRolePanelSlot();

        window.requestAnimationFrame(function () {
            resetRolePanelMotion(panel);
        });

        scrollRolePanelIntoView(panel);
    }

    function showSection(sectionName) {
        if (!sections) {
            return;
        }

        if (sectionName === 'userRoles') {
            closeRolePanels(false);
            sections.classList.remove('is-roles-active');
            sections.classList.add('is-user-roles-active');
            return;
        }

        closeManagePanels(true, function () {
            sections.classList.remove('is-user-roles-active');
            sections.classList.add('is-roles-active');
        });
    }

    sectionButtons.forEach(function (button) {
        button.addEventListener('click', function (event) {
            event.stopPropagation();
            showSection(button.dataset.roleSection || 'roles');
        });
    });

    if (editPanel && editIdInput && editNameInput && editCancelButton && deletePanel && deleteIdInput && deleteName && deleteCancelButton) {
        editButtons.forEach(function (button) {
            button.addEventListener('click', function (event) {
                event.stopPropagation();
                var isSwitchingFromDelete = deletePanel.classList.contains('is-open');

                closeDeletePanel({ direction: isSwitchingFromDelete ? 'right' : null });
                editIdInput.value = button.dataset.roleId || '';
                editNameInput.value = button.dataset.roleName || '';
                openRolePanel(editPanel, isSwitchingFromDelete ? 'left' : null);
                editNameInput.focus();
                editNameInput.select();
            });
        });

        deleteButtons.forEach(function (button) {
            button.addEventListener('click', function (event) {
                event.stopPropagation();
                var isSwitchingFromEdit = editPanel.classList.contains('is-open');

                closeEditPanel({ direction: isSwitchingFromEdit ? 'left' : null });
                deleteIdInput.value = button.dataset.roleId || '';
                deleteName.textContent = button.dataset.roleName || '';
                openRolePanel(deletePanel, isSwitchingFromEdit ? 'right' : null);
            });
        });

        editCancelButton.addEventListener('click', function () {
            closeRolePanels(true);
        });

        deleteCancelButton.addEventListener('click', function () {
            closeRolePanels(true);
        });
    }

    manageButtons.forEach(function (button) {
        button.addEventListener('click', function (event) {
            event.stopPropagation();
            var userId = button.dataset.userId || '';
            var targetPanel = null;

            managePanels.forEach(function (panel) {
                if (panel.dataset.userId === userId) {
                    targetPanel = panel;
                }
            });

            var isOpen = targetPanel && targetPanel.classList.contains('is-open');
            closeManagePanels(false);

            if (targetPanel && !isOpen) {
                targetPanel.classList.add('is-open');
                targetPanel.setAttribute('aria-hidden', 'false');
                scrollManagePanelIntoView(targetPanel);
            }
        });
    });

    closeButtons.forEach(function (button) {
        button.addEventListener('click', function () {
            closeManagePanels(true);
        });
    });

    document.addEventListener('click', function (event) {
        var clickedInsideOpenManagePanel = false;
        var clickedInsideRolePanel = (editPanel && editPanel.contains(event.target)) ||
            (deletePanel && deletePanel.contains(event.target));

        if ((isRolePanelOpen(editPanel) || isRolePanelOpen(deletePanel)) &&
            !clickedInsideRolePanel &&
            !event.target.closest('.roleEditTrigger') &&
            !event.target.closest('.roleDeleteTrigger')) {
            closeRolePanels(true);
        }

        managePanels.forEach(function (panel) {
            if (panel.classList.contains('is-open') && panel.contains(event.target)) {
                clickedInsideOpenManagePanel = true;
            }
        });

        if (!clickedInsideOpenManagePanel &&
            !event.target.closest('.roleUsersManageButton') &&
            !event.target.closest('.roleSectionToggle')) {
            closeManagePanels(true);
        }
    });

    if (!filter || !filter.form) {
        return;
    }

    var focusKey = 'roleUsersSearchFocus';
    if (window.sessionStorage.getItem(focusKey) === 'true' || filter.value) {
        window.sessionStorage.removeItem(focusKey);
        filter.focus();
        filter.setSelectionRange(filter.value.length, filter.value.length);
    }

    var submitTimer;
    filter.addEventListener('input', function () {
        window.clearTimeout(submitTimer);
        submitTimer = window.setTimeout(function () {
            window.sessionStorage.setItem(focusKey, 'true');
            filter.form.submit();
        }, 500);
    });
})();
