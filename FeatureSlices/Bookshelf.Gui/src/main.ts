// This file is used for standalone development only
// In production, the module is loaded by the Shell via Module Federation
import BookshelfModule from './BookshelfModule.svelte';

const app = new BookshelfModule({
  target: document.getElementById('app')!,
  props: {
    params: {},
  },
});

export default app;
