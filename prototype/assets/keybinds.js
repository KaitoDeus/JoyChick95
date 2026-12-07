/**
 * JoyChick 95 — Shared Rebindable Key Mapping Module
 * Layout-independent (`event.code`) controls shared between prototype/index.html & prototype/gameplay.html.
 */
(function (global) {
  'use strict';

  const STORAGE_KEY = 'joychick95_keybinds';

  const DEFAULTS = {
    up:       { primary: 'KeyW',   alt: 'ArrowUp' },
    down:     { primary: 'KeyS',   alt: 'ArrowDown' },
    left:     { primary: 'KeyA',   alt: 'ArrowLeft' },
    right:    { primary: 'KeyD',   alt: 'ArrowRight' },
    interact: { primary: 'KeyE',   alt: 'Space' },
    pause:    { primary: 'Escape', alt: 'KeyP' }
  };

  const ACTIONS = [
    { id: 'up',       section: 'move',   en: 'Move Up',          vi: 'Di chuyển lên' },
    { id: 'down',     section: 'move',   en: 'Move Down',        vi: 'Di chuyển xuống' },
    { id: 'left',     section: 'move',   en: 'Move Left',        vi: 'Đi sang trái' },
    { id: 'right',    section: 'move',   en: 'Move Right',       vi: 'Đi sang phải' },
    { id: 'interact', section: 'action', en: 'Interact / Action',vi: 'Tương tác trạm / Cửa' },
    { id: 'pause',    section: 'action', en: 'Pause / Menu',     vi: 'Tạm dừng / Về Menu' }
  ];

  const RESERVED_CODES = new Set([
    'Tab', 'F5', 'F11', 'F12', 'MetaLeft', 'MetaRight', 'ContextMenu'
  ]);

  const CODE_LABELS = {
    ArrowUp: 'UP ARROW',
    ArrowDown: 'DOWN ARROW',
    ArrowLeft: 'LEFT ARROW',
    ArrowRight: 'RIGHT ARROW',
    Space: 'SPACE',
    Escape: 'ESC',
    Enter: 'ENTER',
    ShiftLeft: 'L SHIFT',
    ShiftRight: 'R SHIFT',
    ControlLeft: 'L CTRL',
    ControlRight: 'R CTRL',
    AltLeft: 'L ALT',
    AltRight: 'R ALT',
    Backspace: 'BACKSPACE'
  };

  function cloneBinds(src) {
    const out = {};
    for (const act of ACTIONS) {
      const def = DEFAULTS[act.id];
      const cur = (src && src[act.id]) || {};
      out[act.id] = {
        primary: typeof cur.primary === 'string' && cur.primary ? cur.primary : def.primary,
        alt: typeof cur.alt === 'string' && cur.alt ? cur.alt : def.alt
      };
    }
    return out;
  }

  function load() {
    try {
      const raw = localStorage.getItem(STORAGE_KEY);
      if (!raw) return cloneBinds(DEFAULTS);
      return cloneBinds(JSON.parse(raw));
    } catch (e) {
      return cloneBinds(DEFAULTS);
    }
  }

  function save(binds) {
    const clean = cloneBinds(binds);
    try {
      localStorage.setItem(STORAGE_KEY, JSON.stringify(clean));
    } catch (e) {}
    return clean;
  }

  function formatCode(code) {
    if (!code) return '---';
    if (CODE_LABELS[code]) return CODE_LABELS[code];
    if (code.startsWith('Key')) return code.slice(3);
    if (code.startsWith('Digit')) return code.slice(5);
    if (code.startsWith('Numpad')) return 'NUM ' + code.slice(6);
    return code.toUpperCase();
  }

  function matches(binds, actionId, code) {
    const b = binds[actionId];
    return !!b && (b.primary === code || b.alt === code);
  }

  function injectStyles() {
    if (document.getElementById('jc-kb-style')) return;
    const st = document.createElement('style');
    st.id = 'jc-kb-style';
    st.textContent = `
      .jc-kb-ov {
        position: absolute; inset: 0; background: rgba(20, 12, 13, 0.84);
        display: flex; align-items: center; justify-content: center;
        padding: 8px; z-index: 60; font-family: 'VT323', 'Courier New', monospace;
      }
      .jc-kb-panel {
        width: 100%; max-width: 700px; max-height: calc(100% - 8px); overflow-y: auto;
        background: #2A1D1B; border: 4px solid #211314;
        box-shadow: inset 0 0 0 3px #F2A93B, 0 8px 0 rgba(18,10,10,0.85);
        color: #FFF6E5; padding: 8px 12px;
      }
      .jc-kb-head {
        display: flex; align-items: center; justify-content: space-between;
        border-bottom: 2px solid #4A322C; padding-bottom: 4px; margin-bottom: 5px;
      }
      .jc-kb-title { margin: 0; font-size: 24px; color: #F2A93B; letter-spacing: 0.05em; font-weight: 400; line-height: 1; }
      .jc-kb-hint {
        background: #221615; border: 1px solid #4A322C; padding: 2px 8px;
        font-size: 15px; line-height: 1.1; color: #E6D2B5; margin-bottom: 4px;
      }
      .jc-kb-cols {
        display: grid; grid-template-columns: 1fr 132px 132px; gap: 8px;
        padding: 1px 8px; font-size: 15px; line-height: 1.05; color: #F2A93B;
      }
      .jc-kb-sec {
        font-size: 15px; line-height: 1.05; color: #47A89A; margin: 3px 0 2px 4px; letter-spacing: 0.04em;
      }
      .jc-kb-list { display: flex; flex-direction: column; gap: 3px; }
      .jc-kb-row {
        display: grid; grid-template-columns: 1fr 132px 132px; gap: 8px; align-items: center;
        background: #221615; border: 2px solid #3F2B27; padding: 2px 8px;
      }
      .jc-kb-row.listening { border-color: #F2A93B; background: #35261B; }
      .jc-kb-act { font-size: 17px; line-height: 1.05; color: #FFF6E5; }
      .jc-kb-slot {
        font-family: 'VT323', 'Courier New', monospace; font-size: 17px; font-weight: 400; line-height: 1.05;
        background: #3B2622; color: #FFF6E5; border: 2px solid #211314;
        box-shadow: inset 0 -2px 0 #2D1D1A; padding: 2px 6px; cursor: pointer;
        text-align: center; letter-spacing: 0.03em;
      }
      .jc-kb-slot:hover { border-color: #F2A93B; }
      .jc-kb-slot.alt { color: #E6D2B5; }
      .jc-kb-slot.listening {
        background: #F2A93B; color: #211314; border-color: #FFF6E5;
        box-shadow: inset 0 -2px 0 #C97B22;
      }
      .jc-kb-fixed {
        display: grid; grid-template-columns: 1fr 272px; gap: 8px; align-items: center;
        background: #241918; border: 1px dashed #4A322C; padding: 2px 8px;
        font-size: 15px; line-height: 1.05; color: #9E8D7B; margin-top: 3px;
      }
      .jc-kb-status {
        margin-top: 4px; min-height: 22px; padding: 2px 8px; font-size: 15px; line-height: 1.1;
        border: 1px solid #4A322C; background: #221615; color: #47A89A;
        display: flex; align-items: center;
      }
      .jc-kb-status.warn { background: #3A1918; border-color: #C93B2B; color: #FF9B8E; }
      .jc-kb-foot {
        margin-top: 6px; display: flex; align-items: center; justify-content: space-between; gap: 8px;
      }
      .jc-kb-btn {
        font-family: 'VT323', 'Courier New', monospace; font-size: 18px; font-weight: 400;
        border: 3px solid #211314; padding: 2px 10px; cursor: pointer; line-height: 1.05;
      }
      .jc-kb-btn:active { transform: translateY(2px); }
      .jc-kb-btn.brown { background: #4E342E; color: #FFF6E5; box-shadow: inset 0 -3px 0 #2D1D1A; }
      .jc-kb-btn.gold  { background: #F2A93B; color: #211314; box-shadow: inset 0 -3px 0 #C97B22; }
    `;
    document.head.appendChild(st);
  }

  /**
   * Create and mount an interactive Key Mapping modal controller inside `hostEl`.
   */
  function createController(opts) {
    injectStyles();
    const hostEl = opts.hostEl || document.body;
    const getLang = opts.getLang || (() => 'vi');
    const onBlip = opts.onBlip || (() => {});
    const onSave = opts.onSave || (() => {});
    const onClose = opts.onClose || (() => {});

    const ov = document.createElement('div');
    ov.className = 'jc-kb-ov';
    ov.style.display = 'none';
    ov.innerHTML = `
      <div class="jc-kb-panel" role="dialog" aria-modal="true" aria-labelledby="jc-kb-title">
        <div class="jc-kb-head">
          <h2 class="jc-kb-title" id="jc-kb-title">KEY MAPPING</h2>
          <button type="button" class="jc-kb-btn brown" id="jc-kb-x">✕</button>
        </div>
        <div class="jc-kb-hint" id="jc-kb-hint"></div>
        <div class="jc-kb-cols">
          <span id="jc-kb-col-act">ACTION</span>
          <span style="text-align:center;" id="jc-kb-col-pri">PRIMARY KEY</span>
          <span style="text-align:center;" id="jc-kb-col-alt">ALT KEY</span>
        </div>
        <div class="jc-kb-sec" id="jc-kb-sec-move">MOVEMENT</div>
        <div class="jc-kb-list" id="jc-kb-rows-move"></div>
        <div class="jc-kb-sec" id="jc-kb-sec-act">ACTIONS &amp; SYSTEM</div>
        <div class="jc-kb-list" id="jc-kb-rows-act"></div>
        <div class="jc-kb-fixed">
          <span id="jc-kb-fixed-lbl"></span>
          <span style="text-align:center;color:#E6D2B5;" id="jc-kb-fixed-val">[ 1 ] – [ 5 ] (Fixed)</span>
        </div>
        <div class="jc-kb-status" id="jc-kb-status"></div>
        <div class="jc-kb-foot">
          <span style="font-size:15px;color:#E6D2B5;" id="jc-kb-persist"></span>
          <div style="display:flex;gap:8px;">
            <button type="button" class="jc-kb-btn brown" id="jc-kb-def">DEFAULT</button>
            <button type="button" class="jc-kb-btn brown" id="jc-kb-can">CANCEL</button>
            <button type="button" class="jc-kb-btn gold" id="jc-kb-save">APPLY &amp; SAVE</button>
          </div>
        </div>
      </div>
    `;
    hostEl.appendChild(ov);

    let draft = load();
    let listening = null; // { id, slot }
    let statusMsg = '';
    let statusWarn = false;

    function isOpen() {
      return ov.style.display !== 'none';
    }

    function setStatus(msg, isWarn) {
      statusMsg = msg;
      statusWarn = !!isWarn;
      const el = ov.querySelector('#jc-kb-status');
      el.textContent = msg;
      el.classList.toggle('warn', statusWarn);
    }

    function render() {
      const vi = getLang() === 'vi';
      ov.querySelector('#jc-kb-title').textContent = vi ? 'CẤU HÌNH PHÍM (KEY MAPPING)' : 'KEY MAPPING';
      ov.querySelector('#jc-kb-hint').textContent = vi
        ? 'Bấm vào ô phím muốn đổi rồi nhấn phím bất kỳ trên bàn phím. Nhấn [Esc] để hủy chờ.'
        : 'Click any key slot, then press a keyboard key to rebind. Press [Esc] to cancel listening.';
      ov.querySelector('#jc-kb-col-act').textContent = vi ? 'HÀNH ĐỘNG' : 'ACTION';
      ov.querySelector('#jc-kb-col-pri').textContent = vi ? 'PHÍM CHÍNH' : 'PRIMARY KEY';
      ov.querySelector('#jc-kb-col-alt').textContent = vi ? 'PHÍM PHỤ' : 'SECONDARY / ALT';
      ov.querySelector('#jc-kb-sec-move').textContent = vi ? 'DI CHUYỂN (4 HƯỚNG)' : 'MOVEMENT (4-WAY)';
      ov.querySelector('#jc-kb-sec-act').textContent = vi ? 'THAO TÁC & HỆ THỐNG' : 'ACTIONS & NAVIGATION';
      ov.querySelector('#jc-kb-fixed-lbl').textContent = vi
        ? 'Đổi nhanh bản đồ trong Prototype:'
        : 'Quick Floor Switch (Prototype):';
      ov.querySelector('#jc-kb-fixed-val').textContent = vi
        ? '[ 1 ] – [ 5 ] Phím tắt cố định'
        : '[ 1 ] – [ 5 ] Reserved Shortcuts (Fixed)';
      ov.querySelector('#jc-kb-persist').textContent = vi
        ? 'Lưu tự động trên trình duyệt & đồng bộ sang Gameplay'
        : 'Saved locally & synced to Gameplay';
      ov.querySelector('#jc-kb-def').textContent = vi ? 'MẶC ĐỊNH' : 'DEFAULT';
      ov.querySelector('#jc-kb-can').textContent = vi ? 'HỦY' : 'CANCEL';
      ov.querySelector('#jc-kb-save').textContent = vi ? 'ÁP DỤNG & LƯU' : 'APPLY & SAVE';

      if (!statusMsg) {
        setStatus(vi ? 'Chọn phím bất kỳ để chỉnh sửa — hỗ trợ tự động hoán đổi nếu trùng phím.' : 'Select a key slot to rebind — duplicate keys auto-swap cleanly.', false);
      }

      const moveBox = ov.querySelector('#jc-kb-rows-move');
      const actBox = ov.querySelector('#jc-kb-rows-act');
      moveBox.innerHTML = '';
      actBox.innerHTML = '';

      for (const act of ACTIONS) {
        const isRowListen = listening && listening.id === act.id;
        const priListen = isRowListen && listening.slot === 'primary';
        const altListen = isRowListen && listening.slot === 'alt';
        const row = document.createElement('div');
        row.className = 'jc-kb-row' + (isRowListen ? ' listening' : '');

        const b = draft[act.id];
        row.innerHTML = `
          <div class="jc-kb-act">${vi ? act.vi : act.en}</div>
          <button type="button" class="jc-kb-slot${priListen ? ' listening' : ''}" data-id="${act.id}" data-slot="primary">
            ${priListen ? (vi ? 'NHẤN PHÍM...' : 'PRESS KEY...') : formatCode(b.primary)}
          </button>
          <button type="button" class="jc-kb-slot alt${altListen ? ' listening' : ''}" data-id="${act.id}" data-slot="alt">
            ${altListen ? (vi ? 'NHẤN PHÍM...' : 'PRESS KEY...') : formatCode(b.alt)}
          </button>
        `;
        (act.section === 'move' ? moveBox : actBox).appendChild(row);
      }

      ov.querySelectorAll('.jc-kb-slot').forEach(btn => {
        btn.addEventListener('click', () => {
          onBlip(620, 0.04);
          listening = { id: btn.dataset.id, slot: btn.dataset.slot };
          const vi = getLang() === 'vi';
          setStatus(vi ? 'Đang chờ nhận phím mới... (Nhấn Esc để hủy)' : 'Listening for new key... (Press Esc to cancel)', false);
          render();
        });
      });
    }

    function open() {
      draft = load();
      listening = null;
      statusMsg = '';
      statusWarn = false;
      ov.style.display = 'flex';
      render();
    }

    function close(savedChanged) {
      listening = null;
      ov.style.display = 'none';
      onClose(!!savedChanged);
    }

    function onKeyDown(e) {
      if (!isOpen()) return;
      if (!listening) {
        if (e.code === 'Escape') {
          e.preventDefault();
          e.stopPropagation();
          onBlip(440, 0.04);
          close(false);
        }
        return;
      }

      e.preventDefault();
      e.stopPropagation();
      const vi = getLang() === 'vi';
      const code = e.code;

      if (code === 'Escape') {
        listening = null;
        onBlip(360, 0.04);
        setStatus(vi ? 'Đã hủy chờ gán phím.' : 'Key rebind cancelled.', false);
        render();
        return;
      }

      if (RESERVED_CODES.has(code) || /^Digit[1-5]$/.test(code)) {
        onBlip(190, 0.08);
        setStatus(
          vi
            ? `Phím [${formatCode(code)}] là phím hệ thống / chuyển tầng cố định — vui lòng chọn phím khác!`
            : `Key [${formatCode(code)}] is reserved for browser / floor shortcuts — choose another key!`,
          true
        );
        return;
      }

      const targetId = listening.id;
      const targetSlot = listening.slot;
      const prevCode = draft[targetId][targetSlot];

      // Check collision across all actions & slots -> auto-swap cleanly
      let swappedWith = null;
      for (const act of ACTIONS) {
        for (const s of ['primary', 'alt']) {
          if (act.id === targetId && s === targetSlot) continue;
          if (draft[act.id][s] === code) {
            draft[act.id][s] = prevCode;
            swappedWith = { act, slot: s };
          }
        }
      }

      draft[targetId][targetSlot] = code;
      listening = null;

      if (swappedWith) {
        onBlip(700, 0.06);
        const targetAct = ACTIONS.find(a => a.id === targetId);
        setStatus(
          vi
            ? `Đã hoán đổi [${formatCode(code)}] ↔ [${formatCode(prevCode)}] (${targetAct.vi} ↔ ${swappedWith.act.vi}).`
            : `Auto-swapped [${formatCode(code)}] <-> [${formatCode(prevCode)}] (${targetAct.en} <-> ${swappedWith.act.en}).`,
          true
        );
      } else {
        onBlip(780, 0.05);
        setStatus(
          vi
            ? `Đã gán tạm [${formatCode(code)}] — nhớ bấm "ÁP DỤNG & LƯU" để lưu lại.`
            : `Assigned [${formatCode(code)}] — click "APPLY & SAVE" to persist.`,
          false
        );
      }
      render();
    }

    window.addEventListener('keydown', onKeyDown, true);

    ov.querySelector('#jc-kb-x').addEventListener('click', () => { onBlip(440, 0.04); close(false); });
    ov.querySelector('#jc-kb-can').addEventListener('click', () => { onBlip(440, 0.04); close(false); });
    ov.querySelector('#jc-kb-def').addEventListener('click', () => {
      onBlip(520, 0.05);
      draft = cloneBinds(DEFAULTS);
      listening = null;
      const vi = getLang() === 'vi';
      setStatus(vi ? 'Đã khôi phục mặc định (bấm ÁP DỤNG & LƯU để ghi).' : 'Defaults restored (click APPLY & SAVE to persist).', false);
      render();
    });
    ov.querySelector('#jc-kb-save').addEventListener('click', () => {
      onBlip(880, 0.07);
      const saved = save(draft);
      onSave(saved);
      close(true);
    });

    return { open, close, isOpen, render };
  }

  global.JoyChickKeybinds = {
    STORAGE_KEY,
    DEFAULTS,
    ACTIONS,
    load,
    save,
    formatCode,
    matches,
    createController
  };
})(window);
