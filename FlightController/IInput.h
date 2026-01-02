#ifndef IINPUT_H
#define IINPUT_H

class IInput {
public:
    virtual void init() = 0;   
    virtual void update() = 0; 

    virtual ~IInput() {}
};

#endif