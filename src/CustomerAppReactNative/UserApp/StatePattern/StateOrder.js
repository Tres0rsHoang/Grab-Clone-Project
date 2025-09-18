class Context {
    constructor() {
      this.state = null;
    }
  
    setState(state) {
      this.state = state;
    }
  
    request() {
      if (this.state) {
        this.state.handle();
      } else {
        console.log('Please set a state first.');
      }
    }
}
class State {
    handle() {
      throw new Error('This method should be overridden by concrete states');
    }
}
class CreatedState extends State {
    handle() {
      console.log('Handling request in State A');
    }
}
  
class Rejected extends State {
    handle() {
      console.log('Handling request in State B');
    }
}
class Accepted extends State {
    handle() {
      console.log('Handling request in State B');
    }
}
class Delivered extends State {
    handle() {
      console.log('Handling request in State B');
    }
}
class Canceled extends State {
    handle() {
      console.log('Handling request in State B');
    }
}
class Completed extends State {
    handle() {
      console.log('Handling request in State B');
    }
}
class NotFoundDriver extends State {
    handle() {
      console.log('Handling request in State B');
    }
}
class None extends State {
    handle() {
      console.log('Handling request in State B');
    }
}