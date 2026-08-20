import * as comps from '@/components';

export default {
  install(app) {
    Object.entries(comps).forEach(([name, component]) => {
      app.component(name, component);
    });
  }
};
