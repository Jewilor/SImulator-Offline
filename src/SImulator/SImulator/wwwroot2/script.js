// The web client forwards the current player's appeal options over its existing game connection.
globalThis.siHostlessAppeals = {
    receive(message, requestAppeal) {
        const prefix = "HOSTLESS_APPEALS\n";
        const text = message?.Text ?? message?.text;
        if (!(message?.IsSystem ?? message?.isSystem) || (message?.Sender ?? message?.sender) !== "@" ||
            typeof text !== "string" || !text.startsWith(prefix)) {
            return false;
        }

        const entries = JSON.parse(text.slice(prefix.length));
        this.clear();
        if (entries.length === 0) {
            return true;
        }

        const panel = document.createElement("section");
        panel.id = "hostless-appeals";
        panel.setAttribute("aria-label", "Оспаривание ответов");
        Object.assign(panel.style, {
            position: "fixed", left: "0", right: "0", bottom: "0", zIndex: "9999",
            padding: "0.5rem", maxHeight: "40vh", overflowY: "auto",
            color: "#fff", background: "#18243d", font: "16px system-ui"
        });

        for (const entry of entries) {
            const row = document.createElement("div");
            row.style.margin = "0.3rem";
            const label = document.createElement("span");
            label.textContent = `${entry.name}: ${entry.answer} (${entry.points}) `;
            const button = document.createElement("button");
            button.type = "button";
            button.textContent = "Оспорить";
            button.style.padding = "0.4rem 0.6rem";
            button.addEventListener("click", async () => {
                button.disabled = true;
                try {
                    if (await requestAppeal(entry.id)) {
                        button.textContent = "Оспаривание отправлено";
                    } else {
                        button.textContent = "Оспаривание закрыто";
                    }
                } catch {
                    button.disabled = false;
                }
            });
            row.append(label, button);
            panel.append(row);
        }
        document.body.append(panel);
        return true;
    },

    clear() {
        document.getElementById("hostless-appeals")?.remove();
    }
};

try {
    sigame.run('reactHost');
} catch (e) {
    console.error(e);
}
