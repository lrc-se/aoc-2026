#!/bin/bash

if [[ $2 == "test" ]] || [[ $2 == "test-rel" ]]; then
  echo "### TEST MODE ###"
  input="input-test$3.txt"
else
  input=input.txt
fi
time node aoc.js $1 "$input"
