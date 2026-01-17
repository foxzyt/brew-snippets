# Debounce
Prevents a function from being called too many times in a short period. Useful for search bars and window resizing.

> Usage: const processChange = debounce(() => save(), 300);

```javascript
const debounce = (func, delay) => {
  let timer;
  return (...args) => {
    clearTimeout(timer);
    timer = setTimeout(() => func.apply(this, args), delay);
  };
};
