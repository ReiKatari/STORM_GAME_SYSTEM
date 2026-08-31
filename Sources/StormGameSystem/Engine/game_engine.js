class StormAudioSynth {
    constructor() { this.ctx = null; this.enabled = true; }
    init() {
        if (!this.ctx) {
            const AudioContext = window.AudioContext || window.webkitAudioContext;
            this.ctx = new AudioContext();
        }
        if (this.ctx.state === "suspended") this.ctx.resume();
    }
    playTone(freq, type, duration, startVol = 0.2, endVol = 0) {
        if (!this.enabled || !this.ctx) return;
        try {
            const osc = this.ctx.createOscillator();
            const gain = this.ctx.createGain();
            osc.type = type; osc.frequency.setValueAtTime(freq, this.ctx.currentTime);
            gain.gain.setValueAtTime(startVol, this.ctx.currentTime);
            gain.gain.exponentialRampToValueAtTime(Math.max(endVol, 0.0001), this.ctx.currentTime + duration);
            osc.connect(gain); gain.connect(this.ctx.destination);
            osc.start(); osc.stop(this.ctx.currentTime + duration);
        } catch(e) {}
    }
    playSlash() {
        this.init(); if (!this.ctx) return;
        try {
            const osc = this.ctx.createOscillator();
            const gain = this.ctx.createGain();
            osc.type = "sawtooth";
            osc.frequency.setValueAtTime(320, this.ctx.currentTime);
            osc.frequency.exponentialRampToValueAtTime(80, this.ctx.currentTime + 0.12);
            gain.gain.setValueAtTime(0.25, this.ctx.currentTime);
            gain.gain.exponentialRampToValueAtTime(0.001, this.ctx.currentTime + 0.12);
            osc.connect(gain); gain.connect(this.ctx.destination);
            osc.start(); osc.stop(this.ctx.currentTime + 0.12);
        } catch(e) {}
    }
    playFireball() {
        this.init(); if (!this.ctx) return;
        try {
            const osc = this.ctx.createOscillator();
            const gain = this.ctx.createGain();
            osc.type = "triangle";
            osc.frequency.setValueAtTime(180, this.ctx.currentTime);
            osc.frequency.linearRampToValueAtTime(50, this.ctx.currentTime + 0.25);
            gain.gain.setValueAtTime(0.35, this.ctx.currentTime);
            gain.gain.exponentialRampToValueAtTime(0.001, this.ctx.currentTime + 0.25);
            osc.connect(gain); gain.connect(this.ctx.destination);
            osc.start(); osc.stop(this.ctx.currentTime + 0.25);
        } catch(e) {}
    }
    playHit() { this.init(); this.playTone(110, "square", 0.08, 0.25, 0.001); }
    playBuild() { this.init(); this.playTone(440, "sine", 0.1, 0.2, 0.001); setTimeout(() => this.playTone(660, "sine", 0.15, 0.2, 0.001), 100); }
    playCoin() { this.init(); this.playTone(987.77, "sine", 0.08, 0.2, 0.001); setTimeout(() => this.playTone(1318.51, "sine", 0.18, 0.25, 0.001), 80); }
    playLevelUp() { this.init(); [523.25, 659.25, 783.99, 1046.50].forEach((freq, i) => setTimeout(() => this.playTone(freq, "triangle", 0.2, 0.3, 0.001), i * 110)); }
    playWaveHorn() { this.init(); this.playTone(130.81, "sawtooth", 0.6, 0.4, 0.01); }
}
const audio = new StormAudioSynth();
class StormGameEngine {
    constructor() {
        this.canvas = document.getElementById("gameCanvas");
        this.ctx = this.canvas.getContext("2d");
        this.width = this.canvas.width;
        this.height = this.canvas.height;
        this.mode = "topdown_rpg_strategy";
        this.isPaused = false;
        this.lastTime = performance.now();
        this.keys = {};
        this.mouse = { x: 0, y: 0, isDown: false, startX: 0, startY: 0, isDragging: false };
        this.player = {
            x: 480, y: 300, vx: 0, vy: 0, radius: 18, speed: 200,
            hp: 250, maxHp: 250, mp: 150, maxMp: 150,
            level: 1, exp: 0, nextExp: 100, attackDamage: 35, defense: 8,
            shield: 0, shieldTimer: 0,
            cooldowns: { slash: 0, fireball: 0, shield: 0, storm: 0 },
            facing: { x: 1, y: 0 }, isGrounded: false
        };
        this.resources = { gold: 150, wood: 100, mana: 60 };
        this.buildings = [];
        this.units = [];
        this.selectedUnits = [];
        this.enemies = [];
        this.projectiles = [];
        this.particles = [];
        this.floatingTexts = [];
        this.resourceNodes = [];
        this.platforms = [];
        this.activeBuildType = null;
        this.wave = 1;
        this.waveTimer = 25.0;
        this.waveInterval = 25.0;
        this.waveActive = false;
        this.initWorld();
        this.bindEvents();
        this.bindHostMessages();
    }
    initWorld() {
        this.buildings = [{ id: 1, type: "castle", name: "Main Citadel", x: 480, y: 300, hp: 1200, maxHp: 1200, radius: 36, range: 180, attackTimer: 0, damage: 15 }];
        this.resourceNodes = [
            { type: "gold", x: 220, y: 160, radius: 20 },
            { type: "gold", x: 740, y: 440, radius: 20 },
            { type: "wood", x: 180, y: 460, radius: 24 },
            { type: "wood", x: 780, y: 150, radius: 24 },
            { type: "mana", x: 480, y: 120, radius: 18 }
        ];
        this.platforms = [
            { x: 0, y: 550, width: 960, height: 50 },
            { x: 150, y: 420, width: 180, height: 16 },
            { x: 400, y: 340, width: 160, height: 16 },
            { x: 650, y: 420, width: 180, height: 16 }
        ];
        this.notify("Добро пожаловать в STORM GAME SYSTEM! Управление: WASD + Скиллы (1-4), Постройки (B, T), Наем (R, Y)", "gold");
    }
    bindEvents() {
        window.addEventListener("keydown", (e) => {
            this.keys[e.key.toLowerCase()] = true;
            this.keys[e.code] = true;
            audio.init();
            if (e.key === "1") this.useSkill("slash");
            if (e.key === "2") this.useSkill("fireball");
            if (e.key === "3") this.useSkill("shield");
            if (e.key === "4") this.useSkill("storm");
            if (e.key.toLowerCase() === "b") this.setBuildGhost("barracks");
            if (e.key.toLowerCase() === "t") this.setBuildGhost("tower");
            if (e.key.toLowerCase() === "r") this.trainUnit("swordsman");
            if (e.key.toLowerCase() === "y") this.trainUnit("archer");
        });
        window.addEventListener("keyup", (e) => {
            this.keys[e.key.toLowerCase()] = false;
            this.keys[e.code] = false;
        });
        this.canvas.addEventListener("mousemove", (e) => {
            const rect = this.canvas.getBoundingClientRect();
            this.mouse.x = (e.clientX - rect.left) * (this.width / rect.width);
            this.mouse.y = (e.clientY - rect.top) * (this.height / rect.height);
            if (this.mouse.isDown && !this.activeBuildType) {
                if (Math.hypot(this.mouse.x - this.mouse.startX, this.mouse.y - this.mouse.startY) > 8) {
                    this.mouse.isDragging = true;
                }
            }
        });
        this.canvas.addEventListener("mousedown", (e) => {
            audio.init();
            const rect = this.canvas.getBoundingClientRect();
            const mx = (e.clientX - rect.left) * (this.width / rect.width);
            const my = (e.clientY - rect.top) * (this.height / rect.height);
            if (e.button === 0) {
                this.mouse.isDown = true;
                this.mouse.startX = mx;
                this.mouse.startY = my;
                this.mouse.isDragging = false;
                if (this.activeBuildType) {
                    this.placeBuilding(this.activeBuildType, mx, my);
                    this.activeBuildType = null;
                } else {
                    this.useSkill("slash");
                }
            } else if (e.button === 2) {
                e.preventDefault();
                this.commandSelectedUnits(mx, my);
            }
        });
        this.canvas.addEventListener("mouseup", (e) => {
            if (e.button === 0) {
                if (this.mouse.isDragging) {
                    this.selectUnitsInRect(this.mouse.startX, this.mouse.startY, this.mouse.x, this.mouse.y);
                }
                this.mouse.isDown = false;
                this.mouse.isDragging = false;
            }
        });
        this.canvas.addEventListener("contextmenu", (e) => e.preventDefault());
    }
    bindHostMessages() {
        const handler = (event) => {
            try {
                const data = typeof event.data === "string" ? JSON.parse(event.data) : event.data;
                this.handleHostCommand(data);
            } catch (e) {}
        };
        window.addEventListener("message", handler);
        if (window.chrome && window.chrome.webview) {
            window.chrome.webview.addEventListener("message", handler);
        }
    }
    handleHostCommand(msg) {
        if (!msg || !msg.action) return;
        if (msg.action === "setMode") this.setMode(msg.mode);
        else if (msg.action === "updatePlayerStats") {
            Object.assign(this.player, msg.stats);
            this.notify("Параметры героя обновлены AI Агентом!", "gold");
        } else if (msg.action === "spawnWave") this.spawnWave(msg.waveNumber || this.wave);
        else if (msg.action === "addResources") {
            this.resources.gold += (msg.gold || 0);
            this.resources.wood += (msg.wood || 0);
            this.resources.mana += (msg.mana || 0);
            this.notify(`Получены ресурсы: +${msg.gold || 0}G, +${msg.wood || 0}W`, "gold");
        } else if (msg.action === "resetGame") this.resetGame();
    }
    sendToHost(type, payload) {
        const msg = JSON.stringify({ type, payload });
        if (window.chrome && window.chrome.webview) window.chrome.webview.postMessage(msg);
    }
    setMode(newMode) {
        this.mode = newMode;
        document.getElementById("lbl-mode").innerText = newMode === "platformer_rpg" ? "2D Action Platformer RPG" : "2D Top-Down RPG & Strategy";
        if (newMode === "platformer_rpg") {
            this.player.y = 480; this.player.vx = 0; this.player.vy = 0;
        }
        this.notify(`Режим переключен: ${document.getElementById("lbl-mode").innerText}`, "gold");
    }
    resetGame() {
        this.player.hp = this.player.maxHp; this.player.mp = this.player.maxMp;
        this.player.x = 480; this.player.y = 300;
        this.resources = { gold: 150, wood: 100, mana: 60 };
        this.enemies = []; this.units = []; this.selectedUnits = [];
        this.wave = 1; this.waveTimer = 25.0;
        this.initWorld();
        this.notify("Игра сброшена к начальному состоянию.");
    }
    notify(text, type = "info") {
        const box = document.getElementById("notification-box");
        if (!box) return;
        const msg = document.createElement("div");
        msg.className = `toast-msg ${type}`;
        msg.innerText = text;
        box.appendChild(msg);
        setTimeout(() => { if (msg.parentNode) msg.remove(); }, 3500);
    }
    useSkill(skill) {
        if (skill === "slash" && this.player.cooldowns.slash <= 0) {
            audio.playSlash();
            this.player.cooldowns.slash = 0.35;
            const range = 65;
            const baseAngle = Math.atan2(this.player.facing.y, this.player.facing.x);
            for (let i = 0; i < 8; i++) {
                const a = baseAngle - 0.7 + (1.4 * i / 8);
                this.particles.push({
                    x: this.player.x + Math.cos(a) * range * 0.7,
                    y: this.player.y + Math.sin(a) * range * 0.7,
                    vx: Math.cos(a) * 80, vy: Math.sin(a) * 80,
                    radius: 3, color: "#38bdf8", alpha: 1, life: 0.2
                });
            }
            this.enemies.forEach(e => {
                if (Math.hypot(e.x - this.player.x, e.y - this.player.y) < range + e.radius) {
                    this.damageEnemy(e, this.player.attackDamage, true);
                }
            });
        } else if (skill === "fireball" && this.player.cooldowns.fireball <= 0 && this.player.mp >= 25) {
            this.player.mp -= 25;
            audio.playFireball();
            this.player.cooldowns.fireball = 1.0;
            const targetAngle = Math.atan2(this.mouse.y - this.player.y, this.mouse.x - this.player.x);
            this.projectiles.push({
                x: this.player.x, y: this.player.y,
                vx: Math.cos(targetAngle) * 380, vy: Math.sin(targetAngle) * 380,
                radius: 8, damage: 85, color: "#f97316", fromPlayer: true, life: 2.0
            });
        } else if (skill === "shield" && this.player.cooldowns.shield <= 0 && this.player.mp >= 30) {
            this.player.mp -= 30;
            audio.playTone(550, "sine", 0.4, 0.25);
            this.player.cooldowns.shield = 5.0;
            this.player.shield = 100;
            this.player.shieldTimer = 5.0;
            this.notify("Активирован ледяной барьер (+100 защиты)!", "gold");
        } else if (skill === "storm" && this.player.cooldowns.storm <= 0 && this.player.mp >= 50) {
            this.player.mp -= 50;
            audio.playTone(180, "sawtooth", 0.6, 0.4);
            this.player.cooldowns.storm = 4.0;
            this.enemies.forEach(e => {
                if (Math.hypot(e.x - this.player.x, e.y - this.player.y) < 260) {
                    this.damageEnemy(e, 120, false);
                }
            });
            for (let i = 0; i < 24; i++) {
                const a = (Math.PI * 2 * i) / 24;
                this.particles.push({
                    x: this.player.x, y: this.player.y,
                    vx: Math.cos(a) * 220, vy: Math.sin(a) * 220,
                    radius: 4, color: "#e11d48", alpha: 1, life: 0.35
                });
            }
            this.notify("ШТОРМОВЫЙ ШКВАЛ поразил всех врагов вокруг!", "warn");
        }
    }
    setBuildGhost(type) {
        this.activeBuildType = type;
        this.notify(`Режим строительства: ${type.toUpperCase()}. Кликните для постройки.`, "gold");
    }
    placeBuilding(type, x, y) {
        let goldCost = type === "tower" ? 40 : 50;
        let woodCost = type === "tower" ? 20 : 30;
        if (this.resources.gold < goldCost || this.resources.wood < woodCost) {
            this.notify(`Недостаточно ресурсов! Требуется ${goldCost}G и ${woodCost}W.`, "warn");
            return;
        }
        this.resources.gold -= goldCost;
        this.resources.wood -= woodCost;
        audio.playBuild();
        this.buildings.push({
            id: Date.now(), type, name: type === "tower" ? "Storm Guard Tower" : "Barracks",
            x, y, hp: type === "tower" ? 400 : 500, maxHp: type === "tower" ? 400 : 500,
            radius: type === "tower" ? 22 : 30, range: 220, attackTimer: 0, damage: 28
        });
        this.notify(`Постройка завершена!`, "gold");
    }
    trainUnit(unitType) {
        const cost = unitType === "archer" ? 40 : 30;
        if (this.resources.gold < cost) {
            this.notify(`Недостаточно золота (${cost}G)!`, "warn");
            return;
        }
        if (this.units.length >= 15) {
            this.notify("Лимит армии исчерпан!", "warn");
            return;
        }
        this.resources.gold -= cost;
        audio.playTone(392, "triangle", 0.2, 0.2);
        this.units.push({
            id: Date.now() + Math.random(), type: unitType,
            name: unitType === "archer" ? "Shadow Archer" : "Royal Knight",
            x: this.player.x + (Math.random() * 40 - 20), y: this.player.y + (Math.random() * 40 - 20),
            targetX: this.player.x, targetY: this.player.y,
            hp: unitType === "archer" ? 90 : 140, maxHp: unitType === "archer" ? 90 : 140,
            damage: unitType === "archer" ? 18 : 24, speed: 130, range: unitType === "archer" ? 220 : 35,
            attackCooldown: 0, radius: 12, selected: false
        });
        this.notify(`Нанят юнит! Выделите рамкой для приказа.`, "gold");
    }
    selectUnitsInRect(x1, y1, x2, y2) {
        const left = Math.min(x1, x2), right = Math.max(x1, x2), top = Math.min(y1, y2), bottom = Math.max(y1, y2);
        this.selectedUnits = [];
        this.units.forEach(u => {
            if (u.x >= left && u.x <= right && u.y >= top && u.y <= bottom) {
                u.selected = true; this.selectedUnits.push(u);
            } else u.selected = false;
        });
        if (this.selectedUnits.length > 0) {
            audio.playTone(587.33, "sine", 0.1, 0.15);
            this.notify(`Выбрано: ${this.selectedUnits.length}. Кликните ПКМ в точку карты.`);
        }
    }
    commandSelectedUnits(targetX, targetY) {
        if (this.selectedUnits.length === 0) return;
        audio.playTone(440, "triangle", 0.1, 0.2);
        this.selectedUnits.forEach((u, idx) => {
            u.targetX = targetX + (idx - this.selectedUnits.length / 2) * 20;
            u.targetY = targetY;
        });
        for (let i = 0; i < 8; i++) {
            const a = (Math.PI * 2 * i) / 8;
            this.particles.push({ x: targetX, y: targetY, vx: Math.cos(a) * 60, vy: Math.sin(a) * 60, radius: 2.5, color: "#34d399", alpha: 1, life: 0.25 });
        }
    }
    damageEnemy(enemy, amount, isCrit = false) {
        enemy.hp -= amount;
        audio.playHit();
        this.floatingTexts.push({ x: enemy.x, y: enemy.y - 10, text: `-${amount}` + (isCrit ? "!" : ""), color: isCrit ? "#f43f5e" : "#f87171", alpha: 1, life: 0.7 });
        for (let i = 0; i < 5; i++) {
            this.particles.push({ x: enemy.x, y: enemy.y, vx: (Math.random() - 0.5) * 120, vy: (Math.random() - 0.5) * 120, radius: 2.5, color: "#e11d48", alpha: 1, life: 0.3 });
        }
        if (enemy.hp <= 0) this.killEnemy(enemy);
    }
    killEnemy(enemy) {
        const idx = this.enemies.indexOf(enemy);
        if (idx >= 0) this.enemies.splice(idx, 1);
        audio.playCoin();
        const goldGain = Math.floor(Math.random() * 10) + 8;
        const expGain = 25;
        this.resources.gold += goldGain; this.player.exp += expGain;
        this.floatingTexts.push({ x: enemy.x, y: enemy.y - 24, text: `+${goldGain}🪙 +${expGain}XP`, color: "#facc15", alpha: 1, life: 1.0 });
        if (this.player.exp >= this.player.nextExp) this.levelUp();
        this.sendToHost("enemyDefeated", { enemyType: enemy.type, currentWave: this.wave });
    }
    levelUp() {
        this.player.level += 1;
        this.player.exp -= this.player.nextExp;
        this.player.nextExp = Math.floor(this.player.nextExp * 1.5);
        this.player.maxHp += 40; this.player.hp = this.player.maxHp;
        this.player.maxMp += 25; this.player.mp = this.player.maxMp;
        this.player.attackDamage += 8;
        audio.playLevelUp();
        this.notify(`🎉 УРОВЕНЬ ПОВЫШЕН! Теперь вы Lv.${this.player.level}!`, "gold");
    }
    damagePlayer(amount) {
        if (this.player.shield > 0) {
            const absorbed = Math.min(this.player.shield, amount);
            this.player.shield -= absorbed;
            amount -= absorbed;
        }
        if (amount > 0) {
            this.player.hp -= Math.max(1, amount - this.player.defense);
            audio.playHit();
            this.floatingTexts.push({ x: this.player.x, y: this.player.y - 12, text: `-${amount}`, color: "#ef4444", alpha: 1, life: 0.6 });
        }
        if (this.player.hp <= 0) {
            this.player.hp = 0;
            this.notify("💀 ГЕРОЙ ПАЛ! Нажмите рестарт для новой попытки.", "warn");
        }
    }
    spawnWave(waveNum) {
        audio.playWaveHorn();
        this.waveActive = true;
        const enemyCount = 4 + waveNum * 3;
        this.notify(`⚠️ Волна ${waveNum}: ${enemyCount} врагов атакуют!`, "warn");
        for (let i = 0; i < enemyCount; i++) {
            setTimeout(() => {
                const side = Math.floor(Math.random() * 4);
                let sx = 0, sy = 0;
                if (side === 0) { sx = Math.random() * this.width; sy = -20; }
                else if (side === 1) { sx = this.width + 20; sy = Math.random() * this.height; }
                else if (side === 2) { sx = Math.random() * this.width; sy = this.height + 20; }
                else { sx = -20; sy = Math.random() * this.height; }
                const isBoss = (i === enemyCount - 1 && waveNum % 3 === 0);
                this.enemies.push({
                    id: Date.now() + Math.random(), type: isBoss ? "demon_lord" : "goblin",
                    x: sx, y: sy,
                    hp: isBoss ? 600 : (40 + waveNum * 15), maxHp: isBoss ? 600 : (40 + waveNum * 15),
                    damage: isBoss ? 28 : (8 + waveNum * 2), speed: isBoss ? 60 : (90 + Math.random() * 30),
                    radius: isBoss ? 26 : 14, attackTimer: 0
                });
            }, i * 350);
        }
    }
    update(dt) {
        if (this.isPaused) return;
        if (!this.waveActive && this.enemies.length === 0) {
            this.waveTimer -= dt;
            if (this.waveTimer <= 0) {
                this.spawnWave(this.wave);
                this.waveTimer = this.waveInterval;
            }
        } else if (this.enemies.length === 0 && this.waveActive) {
            this.waveActive = false; this.wave++;
            this.notify(`🎉 Волна ${this.wave - 1} отбита! +50G +30M`, "gold");
            this.resources.gold += 50; this.resources.mana += 30;
        }
        for (let k in this.player.cooldowns) {
            if (this.player.cooldowns[k] > 0) this.player.cooldowns[k] -= dt;
        }
        if (this.player.shieldTimer > 0) {
            this.player.shieldTimer -= dt;
            if (this.player.shieldTimer <= 0) this.player.shield = 0;
        }
        if (this.player.mp < this.player.maxMp) this.player.mp = Math.min(this.player.maxMp, this.player.mp + 4 * dt);
        if (this.player.hp < this.player.maxHp && this.player.hp > 0) this.player.hp = Math.min(this.player.maxHp, this.player.hp + 1.5 * dt);
        if (this.mode === "topdown_rpg_strategy") {
            let dx = 0, dy = 0;
            if (this.keys["w"] || this.keys["arrowup"]) dy -= 1;
            if (this.keys["s"] || this.keys["arrowdown"]) dy += 1;
            if (this.keys["a"] || this.keys["arrowleft"]) dx -= 1;
            if (this.keys["d"] || this.keys["arrowright"]) dx += 1;
            if (dx !== 0 || dy !== 0) {
                const len = Math.hypot(dx, dy);
                this.player.x += (dx / len) * this.player.speed * dt;
                this.player.y += (dy / len) * this.player.speed * dt;
                this.player.facing = { x: dx / len, y: dy / len };
            }
        } else {
            this.player.vy += 800 * dt;
            let moveX = 0;
            if (this.keys["a"] || this.keys["arrowleft"]) moveX -= 1;
            if (this.keys["d"] || this.keys["arrowright"]) moveX += 1;
            this.player.x += moveX * this.player.speed * dt;
            this.player.y += this.player.vy * dt;
            this.player.isGrounded = false;
            this.platforms.forEach(p => {
                if (this.player.x + this.player.radius > p.x &&
                    this.player.x - this.player.radius < p.x + p.width &&
                    this.player.y + this.player.radius >= p.y &&
                    this.player.y - this.player.radius < p.y + p.height &&
                    this.player.vy >= 0) {
                    this.player.y = p.y - this.player.radius;
                    this.player.vy = 0;
                    this.player.isGrounded = true;
                }
            });
            if ((this.keys["w"] || this.keys[" "]) && this.player.isGrounded) {
                this.player.vy = -440;
                audio.playTone(350, "sine", 0.15, 0.2);
            }
        }
        this.player.x = Math.max(20, Math.min(this.width - 20, this.player.x));
        this.player.y = Math.max(20, Math.min(this.height - 20, this.player.y));
        this.buildings.forEach(b => {
            if (b.type === "tower") {
                b.attackTimer = (b.attackTimer || 0) + dt;
                if (b.attackTimer >= 1.0) {
                    let closest = null, minDist = b.range;
                    this.enemies.forEach(e => {
                        const d = Math.hypot(e.x - b.x, e.y - b.y);
                        if (d < minDist) { minDist = d; closest = e; }
                    });
                    if (closest) {
                        b.attackTimer = 0;
                        const angle = Math.atan2(closest.y - b.y, closest.x - b.x);
                        this.projectiles.push({ x: b.x, y: b.y, vx: Math.cos(angle) * 320, vy: Math.sin(angle) * 320, radius: 4, damage: b.damage, color: "#38bdf8", fromPlayer: true, life: 1.5 });
                        audio.playTone(600, "sine", 0.08, 0.15);
                    }
                }
            }
        });
        this.units.forEach(u => {
            const dist = Math.hypot(u.targetX - u.x, u.targetY - u.y);
            if (dist > 10) {
                const angle = Math.atan2(u.targetY - u.y, u.targetX - u.x);
                u.x += Math.cos(angle) * u.speed * dt;
                u.y += Math.sin(angle) * u.speed * dt;
            }
            u.attackCooldown = Math.max(0, u.attackCooldown - dt);
            if (u.attackCooldown <= 0) {
                let targetEnemy = null, minDist = u.range;
                this.enemies.forEach(e => {
                    const d = Math.hypot(e.x - u.x, e.y - u.y);
                    if (d < minDist) { minDist = d; targetEnemy = e; }
                });
                if (targetEnemy) {
                    u.attackCooldown = 1.0;
                    if (u.type === "archer") {
                        const a = Math.atan2(targetEnemy.y - u.y, targetEnemy.x - u.x);
                        this.projectiles.push({ x: u.x, y: u.y, vx: Math.cos(a) * 300, vy: Math.sin(a) * 300, radius: 3, damage: u.damage, color: "#facc15", fromPlayer: true, life: 1.5 });
                    } else this.damageEnemy(targetEnemy, u.damage);
                }
            }
        });
        this.enemies.forEach(e => {
            let target = this.player, minDist = Math.hypot(this.player.x - e.x, this.player.y - e.y);
            this.buildings.forEach(b => {
                const d = Math.hypot(b.x - e.x, b.y - e.y);
                if (d < minDist) { minDist = d; target = b; }
            });
            this.units.forEach(u => {
                const d = Math.hypot(u.x - e.x, u.y - e.y);
                if (d < minDist) { minDist = d; target = u; }
            });
            const angle = Math.atan2(target.y - e.y, target.x - e.x);
            if (minDist > e.radius + 15) {
                e.x += Math.cos(angle) * e.speed * dt;
                e.y += Math.sin(angle) * e.speed * dt;
            } else {
                e.attackTimer = (e.attackTimer || 0) + dt;
                if (e.attackTimer >= 1.2) {
                    e.attackTimer = 0;
                    if (target === this.player) this.damagePlayer(e.damage);
                    else {
                        target.hp -= e.damage;
                        if (target.hp <= 0) {
                            const uIdx = this.units.indexOf(target);
                            if (uIdx >= 0) this.units.splice(uIdx, 1);
                        }
                    }
                }
            }
        });
        for (let i = this.projectiles.length - 1; i >= 0; i--) {
            const p = this.projectiles[i];
            p.x += p.vx * dt; p.y += p.vy * dt; p.life -= dt;
            if (p.fromPlayer) {
                for (let j = 0; j < this.enemies.length; j++) {
                    const e = this.enemies[j];
                    if (Math.hypot(e.x - p.x, e.y - p.y) < e.radius + p.radius) {
                        this.damageEnemy(e, p.damage);
                        p.life = 0; break;
                    }
                }
            }
            if (p.life <= 0) this.projectiles.splice(i, 1);
        }
        for (let i = this.particles.length - 1; i >= 0; i--) {
            const pt = this.particles[i];
            pt.x += pt.vx * dt; pt.y += pt.vy * dt; pt.life -= dt;
            pt.alpha = Math.max(0, pt.life / 0.4);
            if (pt.life <= 0) this.particles.splice(i, 1);
        }
        for (let i = this.floatingTexts.length - 1; i >= 0; i--) {
            const ft = this.floatingTexts[i];
            ft.y -= 25 * dt; ft.life -= dt;
            ft.alpha = Math.max(0, ft.life / 0.7);
            if (ft.life <= 0) this.floatingTexts.splice(i, 1);
        }
        this.updateHUD();
    }
    updateHUD() {
        document.getElementById("txt-hp").innerText = `${Math.ceil(this.player.hp)}/${this.player.maxHp}`;
        document.getElementById("bar-hp").style.width = `${(this.player.hp / this.player.maxHp) * 100}%`;
        document.getElementById("txt-mp").innerText = `${Math.ceil(this.player.mp)}/${this.player.maxMp}`;
        document.getElementById("bar-mp").style.width = `${(this.player.mp / this.player.maxMp) * 100}%`;
        document.getElementById("val-gold").innerText = this.resources.gold;
        document.getElementById("val-wood").innerText = this.resources.wood;
        document.getElementById("val-mana").innerText = this.resources.mana;
        document.getElementById("val-units").innerText = `${this.units.length}/15`;
        document.getElementById("lbl-wave").innerText = this.wave;
        document.getElementById("lbl-wave-timer").innerText = this.waveActive ? "ИДЕТ БОЙ!" : `${Math.ceil(this.waveTimer)}s`;
    }
    render() {
        this.ctx.clearRect(0, 0, this.width, this.height);
        this.ctx.strokeStyle = "#1e293b"; this.ctx.lineWidth = 1;
        for (let x = 0; x < this.width; x += 40) {
            this.ctx.beginPath(); this.ctx.moveTo(x, 0); this.ctx.lineTo(x, this.height); this.ctx.stroke();
        }
        for (let y = 0; y < this.height; y += 40) {
            this.ctx.beginPath(); this.ctx.moveTo(0, y); this.ctx.lineTo(this.width, y); this.ctx.stroke();
        }
        if (this.mode === "platformer_rpg") {
            this.platforms.forEach(p => {
                this.ctx.fillStyle = "#334155"; this.ctx.fillRect(p.x, p.y, p.width, p.height);
                this.ctx.strokeStyle = "#38bdf8"; this.ctx.strokeRect(p.x, p.y, p.width, p.height);
            });
        }
        this.resourceNodes.forEach(node => {
            this.ctx.beginPath(); this.ctx.arc(node.x, node.y, node.radius, 0, Math.PI * 2);
            this.ctx.fillStyle = node.type === "gold" ? "#eab308" : (node.type === "wood" ? "#22c55e" : "#0ea5e9");
            this.ctx.fill();
            this.ctx.fillStyle = "#ffffff"; this.ctx.font = "14px Segoe UI"; this.ctx.textAlign = "center";
            this.ctx.fillText(node.type === "gold" ? "🪙" : (node.type === "wood" ? "🌲" : "🔮"), node.x, node.y + 5);
        });
        this.buildings.forEach(b => {
            this.ctx.beginPath(); this.ctx.arc(b.x, b.y, b.radius, 0, Math.PI * 2);
            this.ctx.fillStyle = b.type === "castle" ? "#475569" : (b.type === "tower" ? "#0284c7" : "#059669");
            this.ctx.fill();
            this.ctx.strokeStyle = "#38bdf8"; this.ctx.lineWidth = 2; this.ctx.stroke();
            this.ctx.fillStyle = "#ffffff"; this.ctx.font = "16px Segoe UI"; this.ctx.textAlign = "center";
            this.ctx.fillText(b.type === "castle" ? "🏰" : (b.type === "tower" ? "🗼" : "⚔️"), b.x, b.y + 6);
            this.ctx.fillStyle = "#1e293b"; this.ctx.fillRect(b.x - 20, b.y - b.radius - 10, 40, 4);
            this.ctx.fillStyle = "#22c55e"; this.ctx.fillRect(b.x - 20, b.y - b.radius - 10, 40 * (b.hp / b.maxHp), 4);
        });
        this.units.forEach(u => {
            this.ctx.beginPath(); this.ctx.arc(u.x, u.y, u.radius, 0, Math.PI * 2);
            this.ctx.fillStyle = u.selected ? "#38bdf8" : "#22c55e"; this.ctx.fill();
            this.ctx.fillStyle = "#ffffff"; this.ctx.font = "12px Segoe UI"; this.ctx.textAlign = "center";
            this.ctx.fillText(u.type === "archer" ? "🏹" : "🛡️", u.x, u.y + 4);
        });
        this.enemies.forEach(e => {
            this.ctx.beginPath(); this.ctx.arc(e.x, e.y, e.radius, 0, Math.PI * 2);
            this.ctx.fillStyle = e.type === "demon_lord" ? "#7f1d1d" : "#e11d48"; this.ctx.fill();
            this.ctx.fillStyle = "#ffffff"; this.ctx.font = `${e.radius}px Segoe UI`; this.ctx.textAlign = "center";
            this.ctx.fillText(e.type === "demon_lord" ? "👹" : "👺", e.x, e.y + 5);
        });
        this.ctx.beginPath(); this.ctx.arc(this.player.x, this.player.y, this.player.radius, 0, Math.PI * 2);
        this.ctx.fillStyle = "#0ea5e9"; this.ctx.fill();
        this.ctx.strokeStyle = "#38bdf8"; this.ctx.lineWidth = 3; this.ctx.stroke();
        if (this.player.shield > 0) {
            this.ctx.beginPath(); this.ctx.arc(this.player.x, this.player.y, this.player.radius + 6, 0, Math.PI * 2);
            this.ctx.strokeStyle = "#67e8f9"; this.ctx.lineWidth = 2; this.ctx.stroke();
        }
        this.ctx.fillStyle = "#ffffff"; this.ctx.font = "18px Segoe UI"; this.ctx.textAlign = "center";
        this.ctx.fillText("🧙‍♂️", this.player.x, this.player.y + 6);
        this.projectiles.forEach(p => {
            this.ctx.beginPath(); this.ctx.arc(p.x, p.y, p.radius, 0, Math.PI * 2);
            this.ctx.fillStyle = p.color; this.ctx.fill();
        });
        this.particles.forEach(pt => {
            this.ctx.beginPath(); this.ctx.arc(pt.x, pt.y, pt.radius, 0, Math.PI * 2);
            this.ctx.fillStyle = pt.color; this.ctx.globalAlpha = pt.alpha; this.ctx.fill();
            this.ctx.globalAlpha = 1.0;
        });
        this.floatingTexts.forEach(ft => {
            this.ctx.fillStyle = ft.color; this.ctx.globalAlpha = ft.alpha;
            this.ctx.font = "bold 13px Segoe UI"; this.ctx.textAlign = "center";
            this.ctx.fillText(ft.text, ft.x, ft.y);
            this.ctx.globalAlpha = 1.0;
        });
        if (this.mouse.isDragging) {
            this.ctx.strokeStyle = "#38bdf8"; this.ctx.fillStyle = "rgba(14, 165, 233, 0.15)";
            const w = this.mouse.x - this.mouse.startX, h = this.mouse.y - this.mouse.startY;
            this.ctx.fillRect(this.mouse.startX, this.mouse.startY, w, h);
            this.ctx.strokeRect(this.mouse.startX, this.mouse.startY, w, h);
        }
        if (this.activeBuildType) {
            this.ctx.beginPath(); this.ctx.arc(this.mouse.x, this.mouse.y, this.activeBuildType === "tower" ? 22 : 30, 0, Math.PI * 2);
            this.ctx.fillStyle = "rgba(56, 189, 248, 0.35)"; this.ctx.fill();
            this.ctx.strokeStyle = "#38bdf8"; this.ctx.stroke();
        }
    }
    start() {
        const loop = (now) => {
            const dt = Math.min((now - this.lastTime) / 1000, 0.1);
            this.lastTime = now;
            this.update(dt);
            this.render();
            requestAnimationFrame(loop);
        };
        requestAnimationFrame(loop);
    }
}
let engine = null;
window.addEventListener("DOMContentLoaded", () => {
    engine = new StormGameEngine();
    engine.start();
});
function triggerAction(action) { if (engine) engine.useSkill(action); }
function triggerBuild(type) { if (engine) engine.setBuildGhost(type); }
function triggerTrain(type) { if (engine) engine.trainUnit(type); }
