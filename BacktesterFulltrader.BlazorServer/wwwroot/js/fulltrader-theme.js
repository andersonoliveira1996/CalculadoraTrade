(function(){
  const KEY = 'fulltrader_theme';
  function applyTheme(theme){
    if(theme==='dark') document.documentElement.classList.add('dark');
    else document.documentElement.classList.remove('dark');
  }
  // on load
  const stored = localStorage.getItem(KEY) || (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light');
  applyTheme(stored);
  // expose toggle
  window.FulltraderTheme = {
    current: stored,
    toggle: function(){
      this.current = this.current === 'dark' ? 'light' : 'dark';
      localStorage.setItem(KEY, this.current);
      applyTheme(this.current);
      return this.current;
    },
    set: function(t){
      this.current = t==='dark' ? 'dark' : 'light';
      localStorage.setItem(KEY, this.current);
      applyTheme(this.current);
    }
  };
})();