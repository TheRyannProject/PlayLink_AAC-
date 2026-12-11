import unittest
from serial_lines import read_line
class Port:
 def __init__(self,data):self.data=bytearray(data)
 @property
 def in_waiting(self):return len(self.data)
 def read(self,n):result=bytes(self.data[:n]);del self.data[:n];return result
class LineTests(unittest.TestCase):
 def test_multiple_lines_and_partial_reads(self):
  p=Port(b'first\nsecond\npart');self.assertEqual(b'first\n',read_line(p,20));self.assertEqual(b'second\n',read_line(p,20));self.assertEqual(b'',read_line(p,20));p.data.extend(b'ial\n');self.assertEqual(b'partial\n',read_line(p,20))
 def test_oversized_line_is_discarded(self):
  p=Port(b'x'*6000+b'\nvalid\n');self.assertEqual(b'',read_line(p,20));self.assertEqual(b'valid\n',read_line(p,20))
