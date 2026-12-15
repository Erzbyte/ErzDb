/**
 * ErzDb - Lightweight Zero-Dependency In-Memory JSON Query Engine
 * @author bitarbyter (Erzbyte)
 * @license MIT
 */
const ErzDb = (() => {
    const db = {};

    async function loadJson(name, path) {
        const res = await fetch(path);
        if (!res.ok) throw new Error(`Failed to load ${path} (${res.status})`);
        db[name] = await res.json();
        return db[name];
    }

    async function loadAll(paths) {
        await Promise.all(
            paths.map(path => {
                const name = path.split("/").pop().replace(/\.json$/i, "");
                return loadJson(name, path);
            })
        );
        return db;
    }

    function set(name, data) {
        db[name] = Array.isArray(data) ? data : [];
        return db[name];
    }

    function get(name) {
        return db[name] || [];
    }

    function filter(name, fn) {
        return get(name).filter(fn);
    }

    function find(name, fn) {
        return get(name).find(fn);
    }

    function count(name, where = null) {
        return where ? query(name, { where }).length : get(name).length;
    }

    function insert(name, item) {
        if (!db[name]) db[name] = [];
        db[name].push(item);
        return item;
    }

    function update(name, fn, patch) {
        let updated = 0;
        get(name).forEach(entry => {
            if (fn(entry)) {
                Object.assign(entry, typeof patch === "function" ? patch(entry) : patch);
                updated++;
            }
        });
        return updated;
    }

    function remove(name, fn) {
        if (!db[name]) return 0;
        const before = db[name].length;
        db[name] = db[name].filter(entry => !fn(entry));
        return before - db[name].length;
    }

    function query(name, { where = {}, sort = [], offset = 0, limit = null } = {}) {
        let result = [...get(name)];

        // WHERE mit Wildcard- & Funktions-Unterstützung
        if (where && Object.keys(where).length > 0) {
            result = result.filter(entry =>
                Object.entries(where).every(([key, val]) => {
                    const value = entry[key];
                    if (typeof val === "function") return val(value, entry);
                    if (typeof val === "string" && (val.includes("*") || val.includes("%"))) {
                        const escaped = val.replace(/[.+?^=!:${}()|[\]/\\]/g, "\\$&");
                        const pattern = escaped.replace(/[*%]/g, ".*");
                        const regex = new RegExp(`^${pattern}$`, "i");
                        return regex.test(String(value ?? ""));
                    }
                    return value === val;
                })
            );
        }

        // SORT (unterstützt "feld ASC" und "feld DESC", case-insensitive)
        if (sort.length > 0) {
            result.sort((a, b) => {
                for (const key of sort) {
                    const [field, dir = "ASC"] = key.trim().split(/\s+/);
                    const av = a[field];
                    const bv = b[field];
                    if (av === bv) continue;
                    if (av == null) return 1;
                    if (bv == null) return -1;

                    const cmp = typeof av === "string"
                        ? av.localeCompare(bv, undefined, { numeric: true })
                        : av - bv;

                    if (cmp !== 0) return dir.toUpperCase() === "DESC" ? -cmp : cmp;
                }
                return 0;
            });
        }

        // OFFSET + LIMIT
        if (typeof offset === "number" && offset > 0) {
            result = result.slice(offset);
        }
        if (typeof limit === "number" && limit >= 0) {
            result = result.slice(0, limit);
        }

        return result;
    }

    return {
        loadJson,
        loadAll,
        set,
        get,
        filter,
        find,
        count,
        insert,
        update,
        remove,
        query
    };
})();
